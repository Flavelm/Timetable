using TimetableDto.Hook;
using TimetableDto.Timetable;

namespace TimetableTelegramBot.Model.Filter;

public class EventFilterByMeta(DtoType type) : IEventFilter
{
    public const byte Id = 1;

    public DtoType Type { get; } = type;
    
    public bool Filter(ITimetableDto dto)
    {
        return dto.Type == Type;
    }

    public byte[] ToBlob()
    {
        return [Id, (byte)Type];
    }

    public static IEventFilter Parse(byte[] arg)
    {
        return new EventFilterByMeta((DtoType) arg[0]);
    }

    public bool Equals(IEventFilter? other)
    {
        return other is EventFilterByMeta && Type == other.Type;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((IEventFilter)obj);
    }

    public override int GetHashCode()
    {
        return Type.GetHashCode();
    }
}