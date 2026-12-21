using System.Text.Json.Serialization;
using Dto.Converters;

namespace Dto.Source;

public class TeacherDto : IDto
{
    [JsonPropertyName(IDto.TypePropertyName)] public DtoType Type => DtoType.SourceTeacher;
    [JsonPropertyName("id")] public int Id { get; init; }
    [JsonPropertyName("name")] public string Name { get; init; }
    [JsonPropertyName("getId")] public int GetId { get; init; }
    [JsonPropertyName("is_teacher")] public bool IsTeacher { get; init; }
}

