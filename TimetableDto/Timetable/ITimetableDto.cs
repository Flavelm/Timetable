using System.Text.Json.Serialization;
using TimetableDto.Hook;

namespace TimetableDto.Timetable;

[JsonDerivedType(typeof(GroupDto), (int)DtoType.Groups)]
[JsonDerivedType(typeof(RoomDto), (int)DtoType.Room)]
[JsonDerivedType(typeof(TeacherDto), (int)DtoType.Teacher)]
[JsonDerivedType(typeof(WeekDto), (int)DtoType.Week)]
[JsonDerivedType(typeof(TimetableLessonDto), (int)DtoType.Timetable)]
public interface ITimetableDto : IEquatable<object>
{
    [JsonPropertyName("type")] 
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public DtoType Type { get; }
}