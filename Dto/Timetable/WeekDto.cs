using System.Text.Json.Serialization;
using Dto.Converters;

namespace Dto.Timetable;

public class WeekDto : ITimetableDto, IIdentifiable
{
    [JsonPropertyName(IDto.TypePropertyName)] public DtoType Type => DtoType.Week;
    /// <summary>
    /// Internal id is of type System.Guid at runtime, but for JSON it is a string
    /// NEVER used for Hash
    /// </summary>
    [JsonPropertyName("internal_id")] public string? InternalId { get; init; }
    [JsonPropertyName("start_week")] public string StartWeek { get; set; }
    [JsonPropertyName("end_week")] public string EndWeek { get; set; }
}
