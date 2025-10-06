using Dto.Converters;
using Dto.Timetable;

namespace Dto.Gateway;

public class TeacherLessonDto : LessonDto
{
    public new DtoType Type => DtoType.GroupLesson;
}