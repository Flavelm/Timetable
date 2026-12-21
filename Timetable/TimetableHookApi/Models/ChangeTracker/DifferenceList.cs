using System.Text.Json.Serialization;
using Dto.Converters;
using TimetableHookApi.DtoMapping;
using TimetableHookApi.Models.Abstracts;

namespace TimetableHookApi.Models.ChangeTracker;

public class DifferenceList<T>(List<T>? removed = null, List<T>? added = null) : IDifferenceList where T : IEquatable<T>, IDtoTransformable
{
    [JsonIgnore] private static readonly ModelMap? SReflectionMap = new()
    {
        Model = typeof(DifferenceList<>),
        Dto = typeof(Dto.Delta.DifferenceList<>),
        PropertyMaps = [
            new PropertyMap
            {
                ModelProperty = nameof(Removed),
                DtoProperty = nameof(Dto.Delta.DifferenceList<IDto>.Removed),
                ToDto = (_, o) => (o as IDtoTransformable).ToDto()
            },
            new PropertyMap
            {
                ModelProperty = nameof(Added),
                DtoProperty = nameof(Dto.Delta.DifferenceList<IDto>.Added),
                ToDto = (_, o) => (o as IDtoTransformable).ToDto()
            }
        ],
        PostMapping = (_, _) => { }
    };
    
    [JsonIgnore] public bool IsDirectDto => true;
    [JsonIgnore] public ModelMap? ReflectionMap => SReflectionMap;

    public bool HasDifference => Removed.Count > 0 || Added.Count > 0;
    public List<T> Removed { get; } = removed ?? new List<T>();
    public List<T> Added { get; } = added ?? new List<T>();

    public void Apply(IDifferenceList item)
    {
        if (item is not DifferenceList<T> other)
            throw new ArgumentException("The other list must be of the same type as this one.");
        Apply(other);
    }

    public void Apply(DifferenceList<T> item)
    {
        Removed.AddRange(item.Removed.Except(Removed));
        Added.AddRange(item.Added.Except(Added));
    }

    public object ToDirectDto() => ToDto();

    public Dto.Delta.DifferenceList<IDto> ToDto() => new(
        Removed.Select(e => e.ToDto()).Cast<IDto>().ToList(),
        Added.Select(e => e.ToDto()).Cast<IDto>().ToList()
        );
}

public interface IDifferenceList : IDtoTransformable
{
    public bool HasDifference { get; }
    public void Apply(IDifferenceList item);
}
