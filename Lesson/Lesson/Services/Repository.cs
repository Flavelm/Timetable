using Dto.Converters;
using Dto.Delta;
using Lesson.Mapper;
using Lesson.Model;
using Microsoft.EntityFrameworkCore;

namespace Lesson.Services;

public abstract class Repository<TModel, TDto>(
    ILogger logger,
    DbContext context,
    IMapper<TDto, TModel> modelMapper,
    IMapper<TModel, TDto> dtoMapper
    ) : IRepository<TDto>
    where TModel : class, IKeyable
    where TDto : IDto
{
    protected DbSet<TModel> Set => context.Set<TModel>();

    public async Task<TDto?> GetByIdAsync(Guid id)
    {
        TModel? model = await Set.FindAsync(id);
        return model == null ? default : dtoMapper.Convert(model);
    }

    public async Task<IEnumerable<TDto>> GetByIdsAsync(IEnumerable<Guid> ids)
    {
        HashSet<Guid> set = ids.ToHashSet();
        if (set.Count == 0)
            return [];

        List<TModel> models = await Set
            .Where(e => set.Contains(e.Id!.Value))
            .ToListAsync();

        return models.Select(dtoMapper.Convert).ToList();
    }

    public async Task<IEnumerable<TDto>> GetAllAsync()
    {
        List<TModel> models = await Set.ToListAsync();
        return models.Select(dtoMapper.Convert).ToList();
    }

    public async Task<TDto> CreateAsync(TDto dto)
    {
        TModel model = modelMapper.Convert(dto);

        model.ComputeId();

        await Add(model);

        return dtoMapper.Convert(model);
    }

    public async Task<IEnumerable<TDto>> CreateBulkAsync(IEnumerable<TDto> dtos)
    {
        List<TModel> models = dtos.Select(modelMapper.Convert).ToList();

        models.ForEach(e => e.ComputeId());

        await Add(models);

        return models.Select(dtoMapper.Convert).ToList();
    }
    
    protected virtual async Task Add(TModel model)
    {
        await Set.AddAsync(model);
        await Save();
    }


    protected virtual async Task Add(List<TModel> models)
    {
        await Set.AddRangeAsync(models);
        await Save();
    }

    protected virtual async Task Save()
    {
        await context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        TModel? model = await Set.FindAsync(id);
        if (model == null)
            return false;

        Set.Remove(model);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<int> DeleteBulkAsync(IEnumerable<Guid> ids)
    {
        HashSet<Guid> set = ids.ToHashSet();
        if (set.Count == 0)
            return 0;

        List<TModel> models = await Set
            .Where(e => set.Contains(e.Id!.Value))
            .ToListAsync();

        if (models.Count == 0)
            return 0;

        Set.RemoveRange(models);
        await context.SaveChangesAsync();

        return models.Count;
    }

    public Task<IEnumerable<TDto>> GetAsync(IEnumerable<Guid>? ids)
    {
        if (ids == null)
            return Task.FromResult<IEnumerable<TDto>>([]);

        HashSet<Guid> idsSet = ids.ToHashSet();
        if (idsSet.Count == 0)
            return Task.FromResult<IEnumerable<TDto>>([]);

        List<TDto> items = Set
            .Where(m => idsSet.Contains(m.Id!.Value))
            .AsEnumerable()
            .Select(dtoMapper.Convert)
            .ToList();

        return Task.FromResult<IEnumerable<TDto>>(items);
    }

    public async Task UpdateAsync(DifferenceList<TDto> difference)
    {
        ArgumentNullException.ThrowIfNull(difference);

        HashSet<Guid> removedIds = difference.Removed
            .Select(modelMapper.Convert)
            .Where(e => e.Id.HasValue)
            .Select(e => e.Id!.Value)
            .ToHashSet();

        List<TModel> added = difference.Added
            .Select(modelMapper.Convert)
            .ToList();

        await using var transaction = await context.Database.BeginTransactionAsync();

        try
        {
            if (removedIds.Count > 0)
                Set.RemoveRange(Set.Where(e => removedIds.Contains(e.Id!.Value)));

            if (added.Count > 0)
                await Set.AddRangeAsync(added);

            await context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            logger.LogError(ex, "Error while committing DifferenceList");
            throw;
        }
    }
}
