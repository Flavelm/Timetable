using System.Text.Json.Serialization;
using TimetableDto.Timetable;

namespace TimetableDto.Hook;

//[JsonDerivedType(typeof(DifferenceList<ITimetableDto>), -1)] idk
[JsonDerivedType(typeof(DifferenceList<GroupDto>), (int)DtoType.Groups)]
[JsonDerivedType(typeof(DifferenceList<TeacherDto>), (int)DtoType.Teacher)]
[JsonDerivedType(typeof(DifferenceList<RoomDto>), (int)DtoType.Room)]
[JsonDerivedType(typeof(DifferenceList<WeekDto>), (int)DtoType.Week)]
[JsonDerivedType(typeof(DifferenceList<TimetableLessonDto>), (int)DtoType.Timetable)]
public interface IUpdate
{
    [JsonPropertyName("type")] public DtoType? Type { get; }
}