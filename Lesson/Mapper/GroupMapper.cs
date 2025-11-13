using System.Globalization;
using Dto.Converters;
using Dto.Timetable;
using Lesson.Model;

namespace Lesson.Mapper;

public class GroupMapper 
    : DtoMapper<GroupDto, GroupModel>, IMapper<GroupDto, GroupModel>, IMapper<GroupModel, GroupDto>
{
    public override GroupModel Convert(GroupDto dto)
    {
        var r = new GroupModel
        {
            DtoId = dto.Id,
            Name = dto.Name,
            CuratorId = dto.CuratorId,
            CuratorName = dto.CuratorName,
            StartDate = DateOnly.ParseExact(dto.StartDate, "yyyy-MM-dd", CultureInfo.InvariantCulture),
            EndDate = DateOnly.ParseExact(dto.EndDate, "yyyy-MM-dd", CultureInfo.InvariantCulture),
            StudyForm = dto.StudyForm,
            Course = dto.Course,
            ChildrenDtoId = dto.Child is { Length: > 0 } ? dto.Child.Select(e => e.Id).ToArray() : null
        };
        
        r.ComputeId();
        
        return r;
    }

    public override GroupDto Convert(GroupModel model) => new()
    {
        InternalId = model.Id.ToString(),
        Id = model.DtoId,
        Name = model.Name,
        CuratorId = model.CuratorId,
        CuratorName = model.CuratorName,
        StartDate = model.StartDate.ToString("O"),
        EndDate = model.EndDate.ToString("O"),
        StudyForm = model.StudyForm,
        Course = model.Course
        //Child??? - IDK
    };
}