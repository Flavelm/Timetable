using Dto.Converters;

namespace Dto.Timetable;

public class LessonTimeDto : ITimetableDto
{
    public DtoType Type => DtoType.LessonTime;
    public string Resolver { get; init; }
    public bool Warning { get; init; }
    public string From { get; init; }
    public string To { get; init; }
}