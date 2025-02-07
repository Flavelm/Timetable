using System.Text.Json.Serialization;
using TimetableDto.Hook;

namespace TimetableDto.Timetable;

public class GroupDto : ITimetableDto, INameable
{
    [JsonPropertyName("type")] public DtoType Type => DtoType.Group;
    [JsonPropertyName("id")] public int Id { get; init; }
    [JsonPropertyName("name")] public string Name { get; init; }
    [JsonPropertyName("curator_id")] public int? CuratorId { get; init; }
    [JsonPropertyName("curator_name")] public string? CuratorName { get; init; }
    [JsonPropertyName("start_date")] public string StartDate { get; init; }
    [JsonPropertyName("end_date")] public string EndDate { get; init; }
    [JsonPropertyName("study_form")] public int StudyForm { get; init; }
    [JsonPropertyName("course")] public int Course { get; init; }
    [JsonPropertyName("child")] public GroupDto[] Child { get; init; }
}

