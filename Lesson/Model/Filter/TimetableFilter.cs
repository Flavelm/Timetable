using System.Collections.ObjectModel;
using System.Text.Json.Serialization;
using Lesson.Model.Lesson;

namespace Lesson.Model.Filter;

public class TimetableFilter : INotificationFilter
{
    [JsonIgnore]
    private static readonly ReadOnlyDictionary<Type, TimetableType> Types = new(new Dictionary<Type, TimetableType>
    {
        { typeof(LessonModel), TimetableType.Lesson },
        { typeof(GroupModel), TimetableType.Group },
        { typeof(TeacherModel), TimetableType.Teacher },
        { typeof(RoomModel), TimetableType.Room },
        { typeof(WeekModel), TimetableType.Week }
    });
    
    public TimetableType Type { get; init; }

    public bool Equals(INotificationFilter? other)
    {
        return other is TimetableFilter o && Type == o.Type;
    }

    public bool Filter(object obj)
    {
        if (obj is null)
            return false;
        if (Types.TryGetValue(obj.GetType(), out var type))
            return type == Type;
        return false;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((TimetableFilter)obj);
    }

    public override int GetHashCode() => Type.GetHashCode();
}