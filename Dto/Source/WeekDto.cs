using System.Text.Json.Serialization;
using Dto.Converters;

namespace Dto.Source;

public class WeekDto : IDto
{
    [JsonPropertyName(IDto.TypePropertyName)] public DtoType Type => DtoType.SourceWeek;
    [JsonPropertyName("start_week")] public string StartWeek { get; set; }
    [JsonPropertyName("end_week")] public string EndWeek { get; set; }
}
