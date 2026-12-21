using System.Text;
using Dto.Converters;
using Dto.Delta;
using TimetableHookApi.DtoMapping;
using TimetableHookApi.Models.Abstracts;

namespace TimetableHookApi.Client.Filter;

public class MetaClientFilter : IClientFilter, IDtoTransformable, IEquatable<MetaClientFilter>
{
    private static readonly string KeyStart = new(nameof(MetaClientFilter).Where(char.IsUpper).ToArray());
    
    public DtoType Type { get; }

    private MetaClientFilter(DtoType dtoType)
    {
        Type = dtoType;
    }

    public override string ToString()
    {
        StringBuilder sb = new();
        
        sb.Append(KeyStart).Append(IClientFilter.KeySeparator);

        sb.Append(Type.ToString());
        
        return sb.ToString();
    }

    public static MetaClientFilter FromString(string s)
    {
        if (s is null)
            throw new ArgumentNullException(nameof(s));

        string[] split = s.Split(IClientFilter.KeySeparator);
        if (split.Length != 2)
            throw new ArgumentOutOfRangeException(nameof(s), s, "The line is missing separators");
        if (split[0] != KeyStart)
            throw new FormatException($"String form must be '{KeyStart}-string:type' actual: {s}");
        
        try
        {
            DtoType type = Enum.Parse<DtoType>(split[1]);

            return new(type);
        }
        catch (Exception e)
        {
            throw new FormatException("String form must be '{int:type}-{int:id}-{DateOnly:Date:InvariantCulture}'", e);
        }
    }

    public static MetaClientFilter FromDto(MetaFilterDto dto) => new(dto.Type);

    public static MetaClientFilter By(DtoType type)
    {
        if (type == DtoType.Lesson)
            throw new ArgumentException($"For Lesson use {nameof(TimetableClientFilter)}", nameof(type));
        return new MetaClientFilter(type);
    }

    public bool Equals(MetaClientFilter? o) => o is {} other && other.Type == Type;
    public bool Equals(IClientFilter? other) => other is MetaClientFilter f && Equals(f);

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((MetaClientFilter)obj);
    }

    public override int GetHashCode() => (int)Type;

    public string CacheKey => ToString();
    
    public bool IsDirectDto => true;
    public ModelMap? ReflectionMap => null;

    public object ToDirectDto() => new MetaFilterDto
    {
        FilterType = Type
    };
}
