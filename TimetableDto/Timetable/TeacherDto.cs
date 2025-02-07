using System.Text.Json.Serialization;
using TimetableDto.Hook;

namespace TimetableDto.Timetable;

public class TeacherDto : ITimetableDto, INameable
{
    [JsonPropertyName("type")] public DtoType Type => DtoType.Teacher;
    [JsonPropertyName("id")] public int Id { get; init; }
    [JsonPropertyName("name")] public string Name { get; init; }
    [JsonPropertyName("getId")] public int GetId { get; init; }
    [JsonPropertyName("is_teacher")] public bool IsTeacher { get; init; }
}

