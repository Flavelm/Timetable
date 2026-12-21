using Dto.Converters;
using Dto.Timetable;

namespace Time.Model.Mapper;

public class LessonTimeDtoMapper : DtoMapper<LessonTimeDto, LessonTime>, IMapper<LessonTimeDto, LessonTime>
{
    public override LessonTime Convert(LessonTimeDto dto) => 
        new(
            Enum.Parse<TimeResolverType>(dto.Resolver), 
            TimeOnly.Parse(dto.Start),
            TimeOnly.Parse(dto.End));

    public override LessonTimeDto Convert(LessonTime model) => new()
    {
        Resolver = model.Resolver.ToString(),
        Start = model.Start.ToString("O"),
        End = model.End.ToString("O")
    };
}