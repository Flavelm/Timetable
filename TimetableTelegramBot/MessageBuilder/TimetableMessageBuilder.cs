using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using TimetableDto.Timetable;
using TimetableDto.Types;
using TimetableTelegramBot.Backend;
using TimetableTelegramBot.Model.Filter;

namespace TimetableTelegramBot.MessageBuilder;

public class TimetableMessageBuilder(
    TimetableCommandMessages messages,
    TimetableLessonDto[] lessons,
    DateOnly dateNow
    )
{
    private readonly ReadOnlyCollection<string> dayOfWeek =
        new(new List<string>
        {
            messages.TimetableDayOfWeek.Sunday,
            messages.TimetableDayOfWeek.Monday,
            messages.TimetableDayOfWeek.Tuesday,
            messages.TimetableDayOfWeek.Wednesday,
            messages.TimetableDayOfWeek.Thursday,
            messages.TimetableDayOfWeek.Friday,
            messages.TimetableDayOfWeek.Saturday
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
            { MoodleType.Resource, messages.Moodle.Resource },
            { MoodleType.Task, messages.Moodle.Task },
            { MoodleType.Meeting, messages.Moodle.Meeting },
            { MoodleType.MeetingRecord, messages.Moodle.MeetingRecord }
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
            
            builder.AppendFormat(messages.Moodle.Format, arr);
        }

        return builder.ToString();
    }
    
    public void Build(StringBuilder replyText)
    {
        string header = string.Join('\n', messages.TimetableHeader);
        replyText.AppendLine(string.Format(header,
            dayOfWeek[(int)dateNow.DayOfWeek],
            dateNow.ToString("d", CultureInfo.GetCultureInfo("ru"))));
        
        int appended = 0;
        
        string lessonText = string.Join('\n', messages.Lesson);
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
            
            replyText.AppendFormat(lessonText, toFormat);
            appended++;
        }
        
        if (appended == 0)
            replyText.AppendFormat(messages.DayOff);
    }
}