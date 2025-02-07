using System.Text.Json.Serialization;
using TimetableDto.Hook;

namespace TimetableDto.Timetable;

public class TimetableLessonDto : ITimetableDto
{
    [JsonPropertyName("type")] public DtoType Type => DtoType.Timetable;
    [JsonPropertyName("id")] public int Id { get; init; }
    [JsonPropertyName("date")] public string Date { get; init; }
    [JsonPropertyName("group_id")] public int GroupId { get; init; }
    [JsonPropertyName("subgroup")] public int Subgroup { get; init; }
    [JsonPropertyName("group_name")] public string GroupName { get; init; }
    [JsonPropertyName("group_study_form")] public int GroupStudyForm { get; init; }
    [JsonPropertyName("room_id")] public int? RoomId { get; init; } //Nullable (ex Производственная практика)
    [JsonPropertyName("room_name")] public string? RoomName { get; init; }
    [JsonPropertyName("subject_id")] public int SubjectId { get; init; }
    [JsonPropertyName("subject_name")] public string SubjectName { get; init; }
    [JsonPropertyName("short_name")] public string ShortName { get; init; }
    [JsonPropertyName("index")] public string Index { get; init; }
    [JsonPropertyName("num")] public int OrdinalNumber { get; init; }
    [JsonPropertyName("moodle")] public string? Moodle { get; init; }
    [JsonPropertyName("teacher_id")] public int? TeacherId { get; init; } //Nullable (ex Производственная практика)
    [JsonPropertyName("teacher_surname")] public string? TeacherSurname { get; init; }
    [JsonPropertyName("teacher_name")] public string? TeacherName { get; init; }
    [JsonPropertyName("teacher_secondname")] public string? TeacherSecondname { get; init; }
    [JsonPropertyName("note")] public string? Note { get; init; }
}


