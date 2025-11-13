using Lesson.Model.Lesson;

namespace Lesson.Model.Filter;

public class LessonFilter : INotificationFilter
{
    public LessonRole Role { get; init; }
    public int RoleId { get; init; }

    public bool Filter(object dto)
    {
        if (dto is not LessonModel lesson)
            return false;
        
        bool idIsEquals;
        
        switch (Role)
        {
            case LessonRole.Student:
                idIsEquals = lesson.GroupId == RoleId;
                break;
            case LessonRole.Teacher:
                idIsEquals = lesson.TeacherId == RoleId;
                break;
            case LessonRole.Room:
                idIsEquals = lesson.RoomId == RoleId;
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
        
        return idIsEquals;
    }

    public bool Equals(INotificationFilter? other)
    {
        return other is LessonFilter byLesson
               && Role == byLesson.Role
               && RoleId == byLesson.RoleId;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((LessonFilter)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine((int)Role, RoleId);
    }
}