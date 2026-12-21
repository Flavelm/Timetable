using System.Text.Json.Serialization;
using Dto.Converters;

namespace Dto.Timetable;

public class GroupDto : ITimetableDto, INameable, IIdentifiable
{
    [JsonPropertyName(IDto.TypePropertyName)] public DtoType Type => DtoType.Group;
    /// <summary>
    /// Internal id is of type System.Guid at runtime, but for JSON it is a string
    /// NEVER used for Hash
    /// </summary>
    [JsonPropertyName("internal_id")] public string? InternalId { get; init; }
    [JsonPropertyName("id")] public int Id { get; init; }
    [JsonPropertyName("name")] public string Name { get; init; }
    [JsonPropertyName("curator_id")] public int? CuratorId { get; init; }
    [JsonPropertyName("curator_name")] public string? CuratorName { get; init; }
    [JsonPropertyName("start_date")] public string StartDate { get; init; }
    [JsonPropertyName("end_date")] public string EndDate { get; init; }
    [JsonPropertyName("study_form")] public int StudyForm { get; init; }
    [JsonPropertyName("course")] public int Course { get; init; }
    [JsonPropertyName("child")] public GroupDto[] Child { get; init; }
    
    /// <summary>
    /// This is an id of navigation instead of a Child.
    /// It will never be hashed.
    /// </summary>
    [JsonPropertyName("child_id")] public int[] ChildId { get; init; }
}

