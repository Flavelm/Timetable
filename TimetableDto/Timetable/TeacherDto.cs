using System.Text.Json.Serialization;
using TimetableDto.Hook;

namespace TimetableDto.Timetable;

public class TeacherDto : ITimetableDto
{
    [JsonPropertyName("type")] public DtoType Type => DtoType.Teacher;
    [JsonPropertyName("id")] public int Id { get; set; }
    [JsonPropertyName("name")] public string Name { get; set; }
    [JsonPropertyName("getId")] public int GetId { get; set; }
    [JsonPropertyName("is_teacher")] public bool IsTeacher { get; set; }

    public bool Equals(TeacherDto? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Id == other.Id
               && Name == other.Name
               && GetId == other.GetId 
               && IsTeacher == other.IsTeacher;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((TeacherDto)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id, Name, GetId, IsTeacher);
    }
}

