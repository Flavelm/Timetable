using System.Text.Json.Serialization;
using Dto.Converters;
using Dto.Delta;

namespace Dto.Timetable;

public class LessonQueryDto : IDto
{
    [JsonPropertyName(IDto.TypePropertyName)] public DtoType Type => DtoType.LessonQuery;
    [JsonPropertyName("filterDto")] public TimetableFilterDto? FilterDto { get; init; }
    [JsonPropertyName("weeksCount")] public int? WeeksCount { get; init; }
    [JsonPropertyName("dayOfWeek")] public DayOfWeek? DayOfWeek { get; init; }
    [JsonPropertyName("offset")] public TimeSpan? Offset { get; init; }
}