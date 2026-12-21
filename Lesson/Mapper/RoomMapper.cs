using Dto.Converters;
using Dto.Timetable;
using Lesson.Model;

namespace Lesson.Mapper;

public class RoomMapper 
    : DtoMapper<RoomDto, RoomModel>, IMapper<RoomDto, RoomModel>, IMapper<RoomModel, RoomDto>
{
    public override RoomModel Convert(RoomDto dto)
    {
        var r = new RoomModel
        {
            DtoId = dto.Id,
            Name = dto.Name,
            Capacity = dto.Capacity,
            Note = dto.Note
        };
        
        r.ComputeId();
        
        return r;
    }

    public override RoomDto Convert(RoomModel model) => new()
    {
        InternalId = model.Id.ToString(),
        Id = model.DtoId,
        Name = model.Name,
        Capacity = model.Capacity,
        Note = model.Note
    };
}