using System.Text.Json.Serialization;
using Dto.Converters;
using Dto.Types;

namespace Dto.Timetable;

public class MoodleDto : IDto
{
    [JsonPropertyName(IDto.TypePropertyName)]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public DtoType Type => DtoType.Moodle;
    [JsonPropertyName("moodleType")]
    [JsonConverter(typeof(MoodleTypeEnumConverter))]
    public MoodleType MoodleType { get; init; }
    [JsonPropertyName("note")] public string Note { get; init; }
    [JsonPropertyName("date")] public string Date { get; init; }
    [JsonPropertyName("time")] public string? Time { get; init; }
}