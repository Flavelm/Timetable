using TimetableTelegramBot.Options;

namespace TimetableTelegramBot.Model.Timetable;

public class LessonTimeModel
{
    public TimeOnly Start { get; private init; }
    public TimeOnly End { get; private init; }

    public bool IsAt(TimeOnly time)
    {
        return Start < time && time < End;
    }
    
    public bool IsAt(DateTime time)
    {
        TimeOnly nowTime = TimeOnly.FromDateTime(time);
        return IsAt(nowTime);
    }

    public static LessonTimeModel From(LessonTimeOptions options)
    {
        return new LessonTimeModel
        {
            Start = TimeOnly.Parse(options.From),
            End = TimeOnly.Parse(options.To)
        };
    }
}