using Dto.Converters;
using Dto.Timetable;

namespace Dto.Gateway;

public class RoomLessonDto : LessonDto
{
    public new DtoType Type => DtoType.GroupLesson;
}