using TimetableHookApi.DtoMapping;

namespace TimetableHookApi.Models.Abstracts;

public interface IDtoTransformable
{
    //Note: return value Indicates whether the ToDirectDto method can be called.
    public bool IsDirectDto { get; }
    public ModelMap? ReflectionMap { get; }
    //Note: method throws if it can't make dto
    public object ToDirectDto();
    //TODO public void Validate();
}