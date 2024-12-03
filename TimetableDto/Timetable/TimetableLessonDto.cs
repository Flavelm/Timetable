using System.Text.Json.Serialization;
using TimetableDto.Hook;

namespace TimetableDto.Timetable;

public class TimetableLessonDto : ITimetableDto
{
    [JsonPropertyName("type")] public DtoType Type => DtoType.Timetable;
    [JsonPropertyName("id")] public int Id { get; set; }
    [JsonPropertyName("date")] public string Date { get; set; }
    [JsonPropertyName("group_id")] public int GroupId { get; set; }
    [JsonPropertyName("subgroup")] public int Subgroup { get; set; }
    [JsonPropertyName("group_name")] public string GroupName { get; set; }
    [JsonPropertyName("group_study_form")] public int GroupStudyForm { get; set; }
    [JsonPropertyName("room_id")] public int? RoomId { get; set; } //Nullable (ex Производственная практика)
    [JsonPropertyName("room_name")] public string? RoomName { get; set; }
    [JsonPropertyName("subject_id")] public int SubjectId { get; set; }
    [JsonPropertyName("subject_name")] public string SubjectName { get; set; }
    [JsonPropertyName("short_name")] public string ShortName { get; set; }
    [JsonPropertyName("index")] public string Index { get; set; }
    [JsonPropertyName("num")] public int OrdinalNumber { get; set; }
    [JsonPropertyName("moodle")] public string? Moodle { get; set; }
    [JsonPropertyName("teacher_id")] public int? TeacherId { get; set; } //Nullable (ex Производственная практика)
    [JsonPropertyName("teacher_surname")] public string? TeacherSurname { get; set; }
    [JsonPropertyName("teacher_name")] public string? TeacherName { get; set; }
    [JsonPropertyName("teacher_secondname")] public string? TeacherSecondname { get; set; }
    [JsonPropertyName("note")] public string? Note { get; set; }

    public bool Equals(TimetableLessonDto? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Id == other.Id 
               && Date == other.Date 
               && GroupId == other.GroupId 
               && Subgroup == other.Subgroup 
               && GroupName == other.GroupName 
               && GroupStudyForm == other.GroupStudyForm 
               && RoomId == other.RoomId 
               && RoomName == other.RoomName 
               && SubjectId == other.SubjectId 
               && SubjectName == other.SubjectName 
               && ShortName == other.ShortName 
               && Index == other.Index
               && OrdinalNumber == other.OrdinalNumber
               && Moodle == other.Moodle
               && TeacherId == other.TeacherId
               && TeacherSurname == other.TeacherSurname
               && TeacherName == other.TeacherName
               && TeacherSecondname == other.TeacherSecondname 
               && Note == other.Note;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((TimetableLessonDto)obj);
    }

    public override int GetHashCode()
    {
        var hashCode = new HashCode();
        hashCode.Add(Id);
        hashCode.Add(Date);
        hashCode.Add(GroupId);
        hashCode.Add(Subgroup);
        hashCode.Add(GroupName);
        hashCode.Add(GroupStudyForm);
        hashCode.Add(RoomId);
        hashCode.Add(RoomName);
        hashCode.Add(SubjectId);
        hashCode.Add(SubjectName);
        hashCode.Add(ShortName);
        hashCode.Add(Index);
        hashCode.Add(OrdinalNumber);
        hashCode.Add(Moodle);
        hashCode.Add(TeacherId);
        hashCode.Add(TeacherSurname);
        hashCode.Add(TeacherName);
        hashCode.Add(TeacherSecondname);
        hashCode.Add(Note);
        return hashCode.ToHashCode();
    }
}


