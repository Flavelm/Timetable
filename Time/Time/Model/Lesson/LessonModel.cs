using Dto.Timetable;
using Time.Model.Mapper;

namespace Time.Model.Lesson;

public class LessonModel
{
    private Guid _id;
    private bool _isNormalized = false;

    public Guid Id { get => _id; init => _id = value; }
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
    public MoodleModel[]? Moodle { get; init; }
    public int? TeacherId { get; init; }
    public string? TeacherSurname { get; init; }
    public string? TeacherName { get; init; } 
    public string? TeacherSecondname { get; init; }
    public string? Note { get; init; }

    public void NormalizeId(IMapper<LessonDto, LessonModel> mapper)
    {
        if (_id != Guid.Empty)
            return;

        LessonDto dto = mapper.Convert(this);
        _id = new Hash.Lesson(dto).ComputeKey();
    }
}