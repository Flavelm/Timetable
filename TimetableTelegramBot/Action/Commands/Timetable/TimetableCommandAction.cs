using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using TimetableDto.Timetable;
using TimetableDto.Types;
using TimetableTelegramBot.Backend;
using TimetableTelegramBot.Model.Filter;

namespace TimetableTelegramBot.Action.Commands.Timetable;

public class TimetableCommandAction(
    ITelegramBotClient tg, 
    IOptions<Messages> messages,
    IBackendResponseCache cache
    ) : PlainTextCommandAction(tg)
{
    private readonly ReadOnlyDictionary<int, string> dayOfWeek =
        new(new Dictionary<int, string>
        {
            { 1, messages.Value.Commands.Timetable.Monday },
            { 2, messages.Value.Commands.Timetable.Tuesday },
            { 3, messages.Value.Commands.Timetable.Wednesday },
            { 4, messages.Value.Commands.Timetable.Thursday },
            { 5, messages.Value.Commands.Timetable.Friday },
            { 6, messages.Value.Commands.Timetable.Saturday },
            { 7, messages.Value.Commands.Timetable.Sunday }
        });
    
    private readonly ReadOnlyDictionary<int, KeyValuePair<string, string>> ordinalNumberMondayTime =
        new(new Dictionary<int, KeyValuePair<string, string>>
        {
            { 1, new("8:30", "9:30") },
            { 2, new("9:40", "10:40") },
            { 3, new("11:00", "12:00") },
            { 4, new("12:10", "13:10") },
            { 5, new("14:50", "15:50") },
            { 6, new("15:50", "16:50") },
            { 7, new("17:00", "18:00") },
            { 8, new("18:10", "19:10") }
        });
    
    private readonly ReadOnlyDictionary<int, KeyValuePair<string, string>> ordinalNumberOtherDayTime =
        new(new Dictionary<int, KeyValuePair<string, string>>
        {
            { 1, new("8:30", "10:05") },
            { 2, new("10:15", "11:50") },
            { 3, new("12:10", "13:45") },
            { 4, new("14:05", "15:40") },
            { 5, new("16:00", "17:35") },
            { 6, new("17:45", "19:20") }
        });

    private readonly ReadOnlyDictionary<MoodleType, string> taskName =
        new(new Dictionary<MoodleType, string>
        {
            { MoodleType.Resource, messages.Value.Commands.Timetable.Resource },
            { MoodleType.Task, messages.Value.Commands.Timetable.Task },
            { MoodleType.Meeting, messages.Value.Commands.Timetable.Meeting },
            { MoodleType.MeetingRecord, messages.Value.Commands.Timetable.MeetingRecord }
        });

    private string ParseMoodle(string moodle)
    {
        List<MoodleDto>? moodleDtos = JsonSerializer.Deserialize<List<MoodleDto>>(moodle);
        if (moodleDtos is null)
            return string.Empty;

        StringBuilder builder = new StringBuilder();
        
        foreach (var moodleDto in moodleDtos)
        {
            string date = moodleDto.Date;
            if (DateOnly.TryParse(moodleDto.Date, out var dateParsed))
                date = dateParsed.ToString("d", CultureInfo.GetCultureInfo("ru"));
            
            object?[] arr =
            [
                taskName[moodleDto.Type],
                moodleDto.Url,
                date
            ];
            
            builder.AppendFormat(messages.Value.Commands.Timetable.MoodleFormat, arr);
        }

        return builder.ToString();
    }
    
    public override async Task ExecuteAsync()
    {
        if (UserSettings == null
            || UserSettings.EventFilter is null or { Length: <= 0 })
        {
            Line(messages.Value.Commands.Subscribe.FilterNotFound);
            _ = SendResponseAsync();
            return;
        }
        
        IEventFilter[] filters = UserSettings.EventFilter;
        
        TimetableLessonDto[] lessons = 
            cache.Timetable
                .Where(lesson => 
                    filters.Count(ef => ef.Filter(lesson)) == filters.Length)
                .ToArray();
        
        DateOnly dateNow = DateOnly.FromDateTime(DateTime.Now);

        string header = string.Join('\n', messages.Value.Commands.Timetable.TimetableHeader);
        Line(string.Format(header,
            dayOfWeek[(int)dateNow.DayOfWeek], 
            dateNow.ToString("d", CultureInfo.GetCultureInfo("ru"))));
        
        int appended = 0;
        
        string lessonText = string.Join('\n', messages.Value.Commands.Timetable.Lesson);
        foreach (var lesson in lessons)
        {
            DateOnly date = DateOnly.Parse(lesson.Date);
            if (date != dateNow)
                continue;

            ReadOnlyDictionary<int, KeyValuePair<string, string>> ordinalNumberTime = 
                date.DayOfWeek == DayOfWeek.Monday
                    ? ordinalNumberMondayTime
                    : ordinalNumberOtherDayTime;
            
            object?[] toFormat =
            [
                lesson.OrdinalNumber, 
                ordinalNumberTime[lesson.OrdinalNumber].Key,
                ordinalNumberTime[lesson.OrdinalNumber].Value,
                lesson.SubjectName.Replace("\n", string.Empty),
                lesson.RoomName.Replace("\n", string.Empty),
                lesson.TeacherSurname.Replace("\n", string.Empty),
                lesson.TeacherName.Replace("\n", string.Empty),
                lesson.TeacherSecondname.Replace("\n", string.Empty),
                lesson.Moodle != null ? ParseMoodle(lesson.Moodle) : string.Empty //OPTIONAL
            ];
            
            ReplyText.AppendFormat(lessonText, toFormat);
            appended++;
        }
        
        if (appended == 0)
            ReplyText.AppendFormat(messages.Value.Commands.Timetable.DayOff);
        
        _ = SendResponseAsync();
    }
}