using System.Text.Json.Serialization;
using TimetableDto.Hook;

namespace TimetableDto.Timetable;

public class WeekDto : ITimetableDto
{
    [JsonPropertyName("type")] public DtoType Type => DtoType.Week;
    [JsonPropertyName("start_week")] public string StartWeek { get; set; }
    [JsonPropertyName("end_week")] public string EndWeek { get; set; }
}

