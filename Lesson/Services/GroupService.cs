using Dto.Timetable;
using Lesson.Contexts;
using Lesson.Mapper;
using Lesson.Model;
using Microsoft.EntityFrameworkCore;

namespace Lesson.Services;

public class GroupService(
    ILogger<GroupService> logger,
    LessonContext context,
    IMapper<GroupDto, GroupModel> modelMapper,
    IMapper<GroupModel, GroupDto> dtoMapper)
    : EntityServiceBase<GroupModel, GroupDto>, IGroupService
{
    protected override ILogger Logger { get; } = logger;
    protected override LessonContext Context { get; } = context;
    protected override IMapper<GroupDto, GroupModel> ModelMapper { get; } = modelMapper;
    protected override IMapper<GroupModel, GroupDto> DtoMapper { get; } = dtoMapper;
    
    public async Task<IEnumerable<GroupDto>> GetByIdsAsync(IEnumerable<Guid> ids)
    {
        var models = await Context.Groups
            .Where(g => ids.Contains(g.Id!.Value))
            .ToListAsync();

        return models.Select(DtoMapper.Convert);
    }

    public async Task<IEnumerable<GroupDto>> GetAllAsync()
    {
        var models = await Context.Groups.ToListAsync();
        return models.Select(DtoMapper.Convert);
    }

    public async Task<List<GroupDto>> CreateAsync(List<GroupDto> dtos)
    {
        var models = dtos.Select(dto =>
        {
            var m = ModelMapper.Convert(dto);
            m.ComputeId();
            return m;
        }).ToList();

        await Context.Groups.AddRangeAsync(models);
        await Context.SaveChangesAsync();

        return models.Select(DtoMapper.Convert).ToList();
    }

    public async Task<bool> DeleteAsync(IEnumerable<Guid> ids)
    {
        var models = await Context.Groups
            .Where(g => ids.Contains(g.Id!.Value))
            .ToListAsync();

        if (!models.Any())
            return false;

        Context.Groups.RemoveRange(models);
        await Context.SaveChangesAsync();
        return true;
    }
}

