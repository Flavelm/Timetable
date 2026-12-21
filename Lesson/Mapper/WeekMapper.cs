using System.Globalization;
using Dto.Converters;
using Dto.Timetable;
using Lesson.Model;

namespace Lesson.Mapper;

public class WeekMapper 
    : DtoMapper<WeekDto, WeekModel>, IMapper<WeekDto, WeekModel>, IMapper<WeekModel, WeekDto>
{
    public override WeekModel Convert(WeekDto dto)
    {
        WeekModel r = new()
        {
            StartWeek = DateOnly.ParseExact(dto.StartWeek, "yyyy-MM-dd", CultureInfo.InvariantCulture),
            EndWeek = DateOnly.ParseExact(dto.EndWeek, "yyyy-MM-dd", CultureInfo.InvariantCulture),
        };
        
        r.ComputeId();
        
        return r;
    }

    public override WeekDto Convert(WeekModel model) => new()
    {
        InternalId = model.Id.ToString(),
        StartWeek = model.StartWeek.ToString("O"),
        EndWeek = model.EndWeek.ToString("O")
    };
}