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
    IOptions<FormatOptions> formatOptions)
{
    private readonly FormatOptions _opt = formatOptions.Value;
    private readonly List<Action<StringBuilder>> _steps = [];
    
    public void Date(DateTime dateTime)
    {
        _steps.Add(sb =>
        {
            string dayOfName = lessonTimeService.DayOfWeekName[dateTime.DayOfWeek];
            sb.AppendFormat(formatOptions.Value.LessonDay.TimetableHeader, dayOfName, dateTime);
        });
    }

    public string BuildModel<T>(T instance, ModelFormatOptions formatOptions, Func<PropertiesFormatOptions, bool>? isInvalid = null)
    {
        IConfigurationSection modelsSection = configuration.GetRequiredSection("Model:Format");
        
        Type _tType = instance!.GetType();
        
        List<object?> forFinalFormat = new List<object?>();
        
        foreach (var property in formatOptions.Properties)
        {
            if (isInvalid is not null 
                && isInvalid.Invoke(property))
                continue;
            
            List<object?> forPropertyFormat = new List<object?>();
            foreach (var propertyName in property.Property)
            {
                if (isInvalid is not null
                    && isInvalid.Invoke(property))
                    continue;
                
                PropertyInfo? modelProperty = _tType.GetProperty(propertyName);
                if (modelProperty is null)
                    throw new ArgumentException($"Property {string.Join(' ', property.Property)} not found in {_tType.FullName}");
                
                object? value = modelProperty.GetValue(instance);
                if (value != null)
                {
                    Type valueType = value.GetType();
                    string key = valueType.Name;
                    key = key.EndsWith("[]") ? key.Substring(0, key.Length - 2) : key;
                    ModelFormatOptions? modelFormatOptions = modelsSection
                            .GetSection(key)
                            .Get<ModelFormatOptions>();
                    if (modelFormatOptions != null)
                    {
                        if (!valueType.IsAssignableTo(typeof(IEnumerable)))
                        {
                            value = BuildModel(value, modelFormatOptions);
                        }
                        else
                        {
                            StringBuilder builder = new StringBuilder();
                            foreach (var valueInArr in (IEnumerable)value)
                            {
                                builder.Append(BuildModel(valueInArr, modelFormatOptions));
                            }

                            value = builder.ToString();
                        }
                    }
                    else
                    {
                        value = value.ToString();
                    }
                    if (property.Map != null
                        && value != null
                        && value.ToString() is { } valueStr
                        && property.Map.TryGetValue(valueStr, out var newValue))
                    {
                        value = newValue;
                    }
                }
                    
                forPropertyFormat.Add(value);
                
           
            }
            string finalPart = string.Format(property.Format, forPropertyFormat.ToArray());
            forFinalFormat.Add(finalPart);
        }

        object?[] obj = forFinalFormat.ToArray();
        return string.Format(formatOptions.Format, obj);
    }

    public void Lesson(Role[] visionRole, TimetableLessonDto lessonDto)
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
            HashSet<Role> roles = visionRole.ToHashSet(); 
            var lessonModel = formatOptions.Value.LessonModel;

            sb.Append(
                BuildModel(
                    lesson,
                    lessonModel, 
                    property =>
                        {
                            List<Role> propertyRoles = property.Role is not null 
                                ? property.Role
                                    .Select(Enum.Parse<Role>)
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