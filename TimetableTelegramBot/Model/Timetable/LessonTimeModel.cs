using TimetableTelegramBot.Options;

namespace TimetableTelegramBot.Model.Timetable;

public readonly struct LessonTimeModel
{
    public LessonTimeModel(string start, string end) : this(TimeOnly.Parse(start), TimeOnly.Parse(end))
    {
    }
    
    public LessonTimeModel(TimeOnly start, TimeOnly end)
    {
        Start = start;
        End = end;
    }
    
    public LessonTimeModel(LessonTimeModel other) : this(other.Start, other.End)
    {
    }

    public TimeOnly Start { get; }
    public TimeOnly End { get; }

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