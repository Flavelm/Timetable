using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
using System.Text.Json.Serialization;
using Lesson.Mapper;

namespace Lesson.Model.Lesson;

[Table("Lessons")]
public class LessonModel : IKeyable
{
    [JsonIgnore] public Guid? Id { get; private set; } 
    public int DtoId { get; init; } 
    public DateOnly Date { get; init; }
    public int GroupId { get; init; }
    public int Subgroup { get; init; }
    public string GroupName { get; init; }
    public int GroupStudyForm { get; init; }
    public int? RoomId { get; init; }
    public string? RoomName { get; init; }
    public int SubjectId { get; init; }
    public string SubjectName { get; init; }
    public string ShortName { get; init; }
    public string Index { get; init; }
    public int OrdinalNumber { get; init; }
    public ICollection<Moodle>? Moodle { get; init; }
    public int? TeacherId { get; init; }
    public string? TeacherSurname { get; init; }
    public string? TeacherName { get; init; } 
    public string? TeacherSecondname { get; init; }
    public string? Note { get; init; }
    
    public GroupName AsName => Lesson.GroupName.Parse(GroupName);
    public LessonTime? Time { get; set; }
    
    public void ComputeId() => 
        Id ??= new Hash.Lesson(new LessonMapper().Convert(this)).ComputeKey();
}