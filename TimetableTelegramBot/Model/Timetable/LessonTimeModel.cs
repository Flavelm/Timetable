using TimetableTelegramBot.Options;

namespace TimetableTelegramBot.Model.Timetable;

public readonly struct LessonTimeModel(TimeOnly start, TimeOnly end)
{
    public TimeOnly Start { get; } = start;
    public TimeOnly End { get; } = end;

    public bool IsAt(TimeOnly time)
    {
        return Start < time && time < End;
    }
    
    public bool IsAt(DateTime time)
    {
        TimeOnly nowTime = TimeOnly.FromDateTime(time);
        return IsAt(nowTime);
    }

    public LessonTimeModel Add(TimeSpan span)
    {
        return new LessonTimeModel(Start.Add(span), End.Add(span));
    }

    public static LessonTimeModel From(LessonTimeOptions options)
    {
        return new LessonTimeModel(
            TimeOnly.Parse(options.From),
            TimeOnly.Parse(options.To)
        );
    }
}