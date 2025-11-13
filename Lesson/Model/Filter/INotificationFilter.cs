using System.Text.Json.Serialization;

namespace Lesson.Model.Filter;

[JsonDerivedType(typeof(LessonFilter), "lesson")]
[JsonDerivedType(typeof(TimetableFilter), "timetable")]
public interface INotificationFilter : IEquatable<INotificationFilter>
{
    public bool Filter(object obj);
}