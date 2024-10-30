using System.Text.Json.Serialization;
using TimetableDto.Hook;

namespace TimetableDto.Timetable;

[JsonDerivedType(typeof(GroupDto))]
[JsonDerivedType(typeof(RoomDto))]
[JsonDerivedType(typeof(TeacherDto))]
[JsonDerivedType(typeof(TimetableLessonDto))]
[JsonDerivedType(typeof(WeekDto))]
public interface ITimetableDto : IEquatable<object>
{
    [JsonPropertyName("type")] public DtoType Type { get; }
}