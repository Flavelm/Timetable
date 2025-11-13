using Dto.Timetable;

namespace Lesson.Model.Lesson;

public readonly struct LessonTime(string resolver, TimeOnly start, TimeOnly end)
{
    public string Resolver { get; } = resolver;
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

    public LessonTime Add(TimeSpan span) => new(Resolver, Start.Add(span), End.Add(span));
    public static LessonTime From(LessonTimeDto options) => 
        new(null, TimeOnly.Parse(options.Start), TimeOnly.Parse(options.End));
    public static LessonTime From(string type, string start, string end) =>
        new(type, TimeOnly.Parse(start), TimeOnly.Parse(end));
}