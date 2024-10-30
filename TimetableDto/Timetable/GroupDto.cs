using System.Text.Json.Serialization;
using TimetableDto.Converters;
using TimetableDto.Hook;

namespace TimetableDto.Timetable;

public class GroupDto : ITimetableDto
{
    [JsonPropertyName("type")] public DtoType Type => DtoType.Groups;
    [JsonPropertyName("id")] public int Id { get; set; }
    [JsonPropertyName("name")] [JsonConverter(typeof(GroupNameConverter))] public GroupName Name { get; set; }
    [JsonPropertyName("curator_id")] public int? CuratorId { get; set; }
    [JsonPropertyName("curator_name")] public string? CuratorName { get; set; }
    [JsonPropertyName("start_date")] public string StartDate { get; set; }
    [JsonPropertyName("end_date")] public string EndDate { get; set; }
    [JsonPropertyName("study_form")] public int StudyForm { get; set; }
    [JsonPropertyName("course")] public int Course { get; set; }
    [JsonPropertyName("child")] public GroupDto[] Child { get; set; }


    public override bool Equals(object? o)
    {
        return o is GroupDto group
               && Id == group.Id 
               && Name == group.Name 
               && CuratorId == group.CuratorId
               && CuratorName == group.CuratorName 
               && StartDate == group.StartDate 
               && EndDate == group.EndDate 
               && StudyForm == group.StudyForm 
               && Course == group.Course;
    }

    public bool Equals(GroupDto? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Id == other.Id 
               && Name == other.Name 
               && CuratorId == other.CuratorId 
               && CuratorName == other.CuratorName 
               && StartDate == other.StartDate 
               && EndDate == other.EndDate 
               && StudyForm == other.StudyForm
               && Course == other.Course;
    }

    public override int GetHashCode()
    {
        var hashCode = new HashCode();
        hashCode.Add(Id);
        hashCode.Add(Name);
        hashCode.Add(CuratorId);
        hashCode.Add(CuratorName);
        hashCode.Add(StartDate);
        hashCode.Add(EndDate);
        hashCode.Add(StudyForm);
        hashCode.Add(Course);
        return hashCode.ToHashCode();
    }
}

