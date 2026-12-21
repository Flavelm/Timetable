using Dto.Converters;
using Dto.Timetable;
using Lesson.Model.Lesson;

namespace Lesson.Mapper;

public class LessonTimeMapper 
    : DtoMapper<LessonTimeDto, LessonTime>, IMapper<LessonTimeDto, LessonTime>, IMapper<LessonTime, LessonTimeDto>
{
    public override LessonTime Convert(LessonTimeDto dto) => 
        LessonTime.From(dto.Resolver, dto.Start, dto.End);

    public override LessonTimeDto Convert(LessonTime model) => new()
    {
        Resolver = model.Resolver,
        End = model.End.ToString("O"),
        Start = model.Start.ToString("O")
    };
}