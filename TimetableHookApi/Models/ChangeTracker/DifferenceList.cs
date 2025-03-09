using System.Collections.ObjectModel;
using System.Text.Json.Serialization;
using TimetableDto.Hook;
using TimetableHookApi.DtoMapping;
using TimetableHookApi.Models.Abstracts;

namespace TimetableHookApi.Models.ChangeTracker;

public class DifferenceList<T>(List<T>? removed = null, List<T>? added = null) : IDifferenceList where T : IEquatable<T>
{
    [JsonIgnore] private static readonly ReadOnlyDictionary<Type, DtoType> DtoTypes = new(
        new Dictionary<Type, DtoType>
        {
            { typeof(TimetableDto.Timetable.GroupDto), DtoType.Group },
            { typeof(TimetableDto.Timetable.TeacherDto), DtoType.Teacher },
            { typeof(TimetableDto.Timetable.RoomDto), DtoType.Room },
            { typeof(TimetableDto.Timetable.WeekDto), DtoType.Week },
            { typeof(TimetableDto.Timetable.TimetableLessonDto), DtoType.Timetable }
        });
    
    [JsonIgnore] private static readonly ModelMap? SReflectionMap = new()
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
        ],
        PostMapping = (_, r) =>
        {
            Type ofR = r.GetType();
            var genericArgs = ofR.GetGenericArguments();
            if (genericArgs.Length != 1 
                || !DtoTypes.ContainsKey(genericArgs[0]))
                return;
            var dtoTypeProperty = ofR.GetProperty(nameof(TimetableDto.Hook.DifferenceList<T>.Type));
            if (dtoTypeProperty == null || !dtoTypeProperty.CanWrite)
                return;
            
            dtoTypeProperty.SetValue(r, DtoTypes[genericArgs[0]]);
        }
    };
    
    [JsonIgnore] public bool IsDirectDto => false;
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
    
    public object ToDirectDto() => throw new InvalidOperationException("Model not supported direct conversion");
}

public interface IDifferenceList : IDtoTransformable
{
    public bool HasDifference { get; }
    public void Apply(IDifferenceList item);
}