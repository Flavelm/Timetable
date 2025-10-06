using Dto.Converters;
using Dto.Timetable;

namespace Dto.Gateway;

public class GroupLessonDto : LessonDto
{
    public new DtoType Type => DtoType.GroupLesson;
}