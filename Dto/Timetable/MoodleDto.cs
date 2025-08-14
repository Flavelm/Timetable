using System.Text.Json.Serialization;
using Dto.Types;

namespace Dto.Timetable;

public class MoodleDto
{
    [JsonPropertyName("type")]
    [JsonConverter(typeof(MoodleTypeEnumConverter))]
    public MoodleType Type { get; init; }
    [JsonPropertyName("url")] public string Url { get; init; }
    [JsonPropertyName("date")] public string Date { get; init; }
    [JsonPropertyName("time")] public string? Time { get; init; }
}