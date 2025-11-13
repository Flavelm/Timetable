using Dto.Timetable;
using Lesson.Contexts;
using Lesson.Mapper;
using Lesson.Model;
using Microsoft.EntityFrameworkCore;

namespace Lesson.Services;

public class RoomService(
    ILogger<RoomService> logger,
    LessonContext context,
    IMapper<RoomDto, RoomModel> dtoToModel,
    IMapper<RoomModel, RoomDto> modelToDto) 
    : EntityServiceBase<RoomModel, RoomDto>, IRoomService
{
    protected override ILogger Logger { get; } = logger;
    protected override LessonContext Context { get; } = context;
    protected override IMapper<RoomDto, RoomModel> ModelMapper { get; } = dtoToModel;
    protected override IMapper<RoomModel, RoomDto> DtoMapper { get; } = modelToDto;
    
    public async Task<IEnumerable<RoomDto>> GetAllAsync()
    {
        var models = await Context.Rooms.ToListAsync();
        return models.Select(DtoMapper.Convert);
    }

    public async Task<IEnumerable<RoomDto>> GetByIdsAsync(IEnumerable<Guid> ids)
    {
        var models = await Context.Rooms.Where(r => ids.Contains(r.Id.Value)).ToListAsync();
        return models.Select(DtoMapper.Convert);
    }

    public async Task<IEnumerable<RoomDto>> CreateBulkAsync(IEnumerable<RoomDto> dtos)
    {
        var createdModels = new List<RoomModel>();

        foreach (var dto in dtos)
        {
            try
            {
                var model = ModelMapper.Convert(dto);
                model.ComputeId();
                createdModels.Add(model);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception, "Error while insert");
            }
        }

        if (!createdModels.Any()) return [];

        await Context.Rooms.AddRangeAsync(createdModels);
        await Context.SaveChangesAsync();

        return createdModels.Select(DtoMapper.Convert);
    }

    public async Task<int> DeleteBulkAsync(IEnumerable<Guid> ids)
    {
        var models = await Context.Rooms.Where(r => ids.Contains(r.Id.Value)).ToListAsync();

        if (!models.Any()) return 0;

        Context.Rooms.RemoveRange(models);
        await Context.SaveChangesAsync();

        return models.Count;
    }
}
