using System.Text.Json.Serialization;
using Dto.Converters;

namespace Dto.Timetable;

public class LessonTimeDto : ITimetableDto
{
    [JsonPropertyName("type")] public DtoType Type => DtoType.LessonTime;
    [JsonPropertyName("resolver")] public string Resolver { get; init; }
    [JsonPropertyName("warning")] public bool Warning { get; init; }
    [JsonPropertyName("start")] public string Start { get; init; }
    [JsonPropertyName("end")] public string End { get; init; }
    //TODO IsNow?
}