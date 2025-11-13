using Dto.Timetable;
using Lesson.Contexts;
using Lesson.Mapper;
using Lesson.Model;
using Microsoft.EntityFrameworkCore;

namespace Lesson.Services;

public class WeekService(
    ILogger<WeekService> logger,
    LessonContext context,
    IMapper<WeekDto, WeekModel> dtoToModel,
    IMapper<WeekModel, WeekDto> modelToDto)
    : EntityServiceBase<WeekModel, WeekDto>, IWeekService
{
    protected override ILogger Logger { get; } = logger;
    protected override LessonContext Context { get; } = context;
    protected override IMapper<WeekDto, WeekModel> ModelMapper { get; } = dtoToModel;
    protected override IMapper<WeekModel, WeekDto> DtoMapper { get; } = modelToDto;
    
    public async Task<WeekDto?> GetByIdAsync(Guid id)
    {
        var model = await Context.Weeks.FindAsync(id);
        return model is null ? null : DtoMapper.Convert(model);
    }

    public async Task<IEnumerable<WeekDto>> GetAllAsync()
    {
        var models = await Context.Weeks.ToListAsync();
        return models.Select(DtoMapper.Convert);
    }

    public async Task<WeekDto> CreateAsync(WeekDto dto)
    {
        var model = ModelMapper.Convert(dto);
        model.ComputeId(); // задаём Guid по Hash
        await Context.Weeks.AddAsync(model);
        await Context.SaveChangesAsync();
        return DtoMapper.Convert(model);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var existing = await Context.Weeks.FindAsync(id);
        if (existing is null) return false;

        Context.Weeks.Remove(existing);
        await Context.SaveChangesAsync();
        return true;
    }
}
