using System.Text.Json.Serialization;
using Dto.Converters;

namespace Dto.Timetable;

public class TeacherDto : ITimetableDto, INameable, IIdentifiable
{
    [JsonPropertyName(IDto.TypePropertyName)] public DtoType Type => DtoType.Teacher;
    /// <summary>
    /// Internal id is of type System.Guid at runtime, but for JSON it is a string
    /// NEVER used for Hash
    /// </summary>
    [JsonPropertyName("internal_id")] public string? InternalId { get; init; }
    [JsonPropertyName("id")] public int Id { get; init; }
    [JsonPropertyName("name")] public string Name { get; init; }
    [JsonPropertyName("getId")] public int GetId { get; init; }
    [JsonPropertyName("is_teacher")] public bool IsTeacher { get; init; }
}

