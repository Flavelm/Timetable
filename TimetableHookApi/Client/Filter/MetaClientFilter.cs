using TimetableDto.Hook;

namespace TimetableHookApi.Client.Filter;

public class MetaClientFilter : IClientFilter, IEquatable<MetaClientFilter>
{
    public DtoType Type { get; }

    private MetaClientFilter(DtoType dtoType)
    {
        Type = dtoType;
    }

    public static MetaClientFilter By(DtoType type)
    {
        if (type == DtoType.Timetable)
            throw new ArgumentException($"For Timetable use {nameof(TimetableClientFilter)}", nameof(type));
        return new MetaClientFilter(type);
    }

    public bool Equals(MetaClientFilter? o) => o is {} other && other.Type == Type;
    public bool Equals(IClientFilter? other) => other is { } f && Equals(f);

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((MetaClientFilter)obj);
    }

    public override int GetHashCode() => (int)Type;
    
    public string CacheKey => $"{nameof(MetaClientFilter)}{IClientFilter.KeySeparator}{Type.ToString()}";
}