using Dto.Converters;
using Dto.Timetable;
using Lesson.Model;

namespace Lesson.Mapper;

public class TeacherMapper 
    : DtoMapper<TeacherDto, TeacherModel>, IMapper<TeacherDto, TeacherModel>, IMapper<TeacherModel, TeacherDto>
{
    public override TeacherModel Convert(TeacherDto dto)
    {
        var r = new TeacherModel
        {
            DtoId = dto.Id,
            Name = dto.Name,
            IsTeacher = dto.IsTeacher
        };
        
        r.ComputeId();
        
        return r;
    }

    public override TeacherDto Convert(TeacherModel model) => new()
    {
        InternalId = model.Id.ToString(),
        Id = model.DtoId,
        Name = model.Name,
        GetId = model.DtoId,
        IsTeacher = model.IsTeacher
    };
}