using Dto.Converters;
using Dto.Hook;
using Lesson.Mapper;
using Lesson.Model;
using Microsoft.EntityFrameworkCore;

namespace Lesson.Services;

public abstract class EntityServiceBase<TModel, TDto> : IEntityService<TDto> where TModel : class, IKeyable where TDto : IDto 
{
    protected abstract ILogger Logger { get; }
    protected abstract DbContext Context { get; }
    protected abstract IMapper<TDto, TModel> ModelMapper { get; }
    protected abstract IMapper<TModel, TDto> DtoMapper { get; }

    private DbSet<TModel> Set => Context.Set<TModel>();
    
    public async Task UpdateAsync(DifferenceList<TDto> difference)
    {
        ArgumentNullException.ThrowIfNull(difference);

        HashSet<Guid> removedIds = difference.Removed
            .Select(ModelMapper.Convert)
            .Where(e => e.Id.HasValue)
            .Select(e => e.Id!.Value)
            .ToHashSet();
        List<TModel> added = difference.Added
            .Select(ModelMapper.Convert).ToList();
        
        await using var transaction = await Context.Database.BeginTransactionAsync();

        try
        {
            if (difference.Removed.Count > 0)
                Set.RemoveRange(Set.Where(e => removedIds.Contains(e.Id!.Value)));

            if (difference.Added.Count > 0)
                await Set.AddRangeAsync(added);

            await Context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (Exception exception)
        {
            await transaction.RollbackAsync();
            Logger.LogError(exception, "Error while commiting DifferenceList");
            throw;
        }
    }

    public Task<IEnumerable<TDto>> GetAsync(IEnumerable<Guid>? ids)
    {
        if (ids == null)
            return Task.FromResult<IEnumerable<TDto>>([]);
        
        HashSet<Guid> idsSet = ids.ToHashSet();
        if (idsSet.Count <= 0)
            return Task.FromResult<IEnumerable<TDto>>([]);

        return Task.FromResult<IEnumerable<TDto>>(Set
            .Where(m => idsSet.Contains(m.Id!.Value))
            .AsEnumerable()
            .Select(DtoMapper.Convert)
            .ToList());
    }
}