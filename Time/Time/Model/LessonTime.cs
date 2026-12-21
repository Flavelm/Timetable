using Time.Options;

namespace Time.Model;

public readonly struct LessonTime(TimeResolverType resolver, TimeOnly start, TimeOnly end)
{
    public TimeResolverType Resolver { get; } = resolver;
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

    public LessonTime Add(TimeSpan span)
    {
        return new LessonTime(Resolver, Start.Add(span), End.Add(span));
    }

    public static LessonTime From(LessonTimeOptions options)
    {
        return new LessonTime(
            TimeResolverType.MANUAL,
            TimeOnly.Parse(options.From),
            TimeOnly.Parse(options.To)
        );
    }

    public static LessonTime From(TimeResolverType type, string from, string to) =>
        new(type, TimeOnly.Parse(from), TimeOnly.Parse(to));
}