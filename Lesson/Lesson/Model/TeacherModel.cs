using Lesson.Mapper;

namespace Lesson.Model;

public class TeacherModel : IKeyable
{
    public TimetableType Type => TimetableType.Teacher;
    public Guid? Id { get; private set; }
    public int DtoId { get; init; }
    public string Name { get; init; }
    public bool IsTeacher { get; init; }

    public void ComputeId() => 
        Id ??= new Hash.Teacher(new TeacherMapper().Convert(this)).ComputeKey();
}