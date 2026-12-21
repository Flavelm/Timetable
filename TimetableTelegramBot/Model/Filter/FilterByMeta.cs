using Dto.Converters;
using Dto.Delta;
using Dto.Timetable;

namespace TimetableTelegramBot.Model.Filter;

public class FilterByMeta(DtoType type) : IFilter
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

    public static IFilter Parse(byte[] arg)
    {
        return new FilterByMeta((DtoType) arg[0]);
    }

    public bool Equals(IFilter? other)
    {
        return other is FilterByMeta && Type == other.Type;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((IFilter)obj);
    }

    public override int GetHashCode()
    {
        return Type.GetHashCode();
    }
}
