using System.Text.Json.Serialization;
using TimetableDto.Converters;
using TimetableDto.Hook;

namespace TimetableDto.Timetable;

public class GroupDto : ITimetableDto, INameable
{
    [JsonIgnore] public GroupName AsGroupName { get; set; }
    
    [JsonPropertyName("type")] public DtoType Type => DtoType.Group;
    [JsonPropertyName("id")] public int Id { get; set; }
    [JsonPropertyName("name")] public string Name
    {
        get => AsGroupName.ToString();
        init => AsGroupName = GroupName.Parse(value);
    }
    [JsonPropertyName("curator_id")] public int? CuratorId { get; init; }
    [JsonPropertyName("curator_name")] public string? CuratorName { get; init; }
    [JsonPropertyName("start_date")] public string StartDate { get; init; }
    [JsonPropertyName("end_date")] public string EndDate { get; init; }
    [JsonPropertyName("study_form")] public int StudyForm { get; init; }
    [JsonPropertyName("course")] public int Course { get; init; }
    [JsonPropertyName("child")] public GroupDto[] Child { get; init; }


    public override bool Equals(object? o)
    {
        return o is GroupDto group && Equals(group);
    }

    public bool Equals(GroupDto? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Id == other.Id 
               && Name.Equals(Name) 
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
        hashCode.Add(Child);
        return hashCode.ToHashCode();
    }
}

