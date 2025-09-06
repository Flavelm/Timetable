using System.Collections;
using System.Reflection;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using TimetableDto.Timetable;
using TimetableTelegramBot.Model.Filter;
using TimetableTelegramBot.Model.Timetable;
using TimetableTelegramBot.Options;

namespace TimetableTelegramBot.Services.MessageBuilder;

public class LessonMessageBuilder(
    ILessonTimeService lessonTimeService,
    IConfiguration configuration,
    IOptions<FormatOptions> formatOptions
    ) : ModelFormatter(configuration)
{
    private readonly List<Action<StringBuilder>> _steps = [];
    
    public void Date(DateTime dateTime, string? groupName)
    {
        _steps.Add(sb =>
        {
            string dayOfName = lessonTimeService.DayOfWeekName[dateTime.DayOfWeek];
            sb.AppendFormat(formatOptions.Value.LessonDay.TimetableHeader, dayOfName, dateTime, groupName);
        });
    }
    
    public void Lesson(LessonRole[] visionRole, TimetableLessonDto lessonDto)
    {
        if (visionRole is null)
            throw new ArgumentException("Cannot be null", nameof(visionRole));
        if (lessonDto is null)
            throw new ArgumentException("Cannot be null", nameof(lessonDto));
        if (visionRole.Length <= 0)
            return;

        LessonModel lesson = LessonModel.From(lessonDto);
        lesson.UseTime(lessonTimeService);

        _steps.Add(sb =>
        {
            HashSet<LessonRole> roles = visionRole.ToHashSet(); 
            var lessonModel = formatOptions.Value.LessonModel;

            sb.Append(
                BuildModel(
                    lesson,
                    lessonModel, 
                    property =>
                        {
                            List<LessonRole> propertyRoles = property.Role is not null 
                                ? property.Role
                                    .Select(Enum.Parse<LessonRole>)
                                    .Where(e => e != null)
                                    .ToList() 
                                : [];
                            return property.Role is not null
                                   && propertyRoles.Count(roles.Contains) == 0;
                        }
                    )
                );
        });
    }
    
    public void NoLessons()
    { 
        _steps.Add(sb =>
        {
            sb.Append(formatOptions.Value.LessonDay.DayOff);
        });
    }
    
    public string Build()
    {
        StringBuilder builder = new StringBuilder();
        foreach (var step in _steps)
            step(builder);
        return builder.ToString();
    }
}