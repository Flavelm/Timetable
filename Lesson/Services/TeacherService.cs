using Dto.Timetable;
using Lesson.Contexts;
using Lesson.Mapper;
using Lesson.Model;
using Microsoft.EntityFrameworkCore;

namespace Lesson.Services;

public class TeacherService(
    ILogger<TeacherService>logger,
    LessonContext context,
    IMapper<TeacherDto, TeacherModel> dtoToModel,
    IMapper<TeacherModel, TeacherDto> modelToDto)
    : EntityServiceBase<TeacherModel, TeacherDto>, ITeacherService
{
    protected override ILogger Logger { get; } = logger;
    protected override LessonContext Context { get; } = context;
    protected override IMapper<TeacherDto, TeacherModel> ModelMapper { get; } = dtoToModel;
    protected override IMapper<TeacherModel, TeacherDto> DtoMapper { get; } = modelToDto;
    
    public async Task<IEnumerable<TeacherDto>> CreateAsync(IEnumerable<TeacherDto> dtos)
    {
        var models = dtos.Select(ModelMapper.Convert).ToList();
        models.ForEach(m => m.ComputeId());

        await Context.Teachers.AddRangeAsync(models);
        var affected = await Context.SaveChangesAsync();

        return affected > 0
            ? models.Select(DtoMapper.Convert).ToList()
            : Enumerable.Empty<TeacherDto>();
    }

    public async Task<IEnumerable<TeacherDto>> GetAsync(IEnumerable<Guid>? ids)
    {
        IQueryable<TeacherModel> query = Context.Teachers;

        if (ids is not null && ids.Any())
            query = query.Where(t => ids.Contains(t.Id!.Value));

        var models = await query.ToListAsync();
        return models.Select(DtoMapper.Convert);
    }

    public async Task<bool> DeleteAsync(IEnumerable<Guid> ids)
    {
        var models = await Context.Teachers
            .Where(t => ids.Contains(t.Id!.Value))
            .ToListAsync();

        if (!models.Any())
            return false;

        Context.Teachers.RemoveRange(models);
        await Context.SaveChangesAsync();
        return true;
    }
}
