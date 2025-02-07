using TimetableHookApi.DtoMapping;
using TimetableHookApi.Models.Abstracts;

namespace TimetableHookApi.Models.ChangeTracker;

public interface IDifferenceList : IDtoTransformable;

public class DifferenceList<T>(List<T>? removed = null, List<T>? added = null) : IDifferenceList where T : IEquatable<T>
{
    
    public bool IsDirectDto => false;

    public ModelMap? ReflectionMap { get; } = new()
    {
        Model = typeof(DifferenceList<>),
        Dto = typeof(TimetableDto.Hook.DifferenceList<>),
        PropertyMaps = [
            new PropertyMap
            {
                ModelProperty = nameof(Removed),
                DtoProperty = nameof(TimetableDto.Hook.DifferenceList<T>.Removed),
                ToDto = (_, o) => (o as IDtoTransformable).ToDto()
            },
            new PropertyMap
            {
                ModelProperty = nameof(Added),
                DtoProperty = nameof(TimetableDto.Hook.DifferenceList<T>.Added),
                ToDto = (_, o) => (o as IDtoTransformable).ToDto()
            }
        ]
    };
    
    public List<T> Removed { get; } = removed ?? new List<T>();
    public List<T> Added { get; } = added ?? new List<T>();

    public void Apply(DifferenceList<T> item)
    {
        Removed.AddRange(item.Removed.Except(Removed));
        Added.AddRange(item.Added.Except(Added));
    }
    
    public object ToDirectDto() => throw new InvalidOperationException("Model not supported direct converation");
}