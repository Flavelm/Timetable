using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using TimetableHookApi.Client.Filter;
using TimetableHookApi.Contexts;
using TimetableHookApi.Models.ChangeTracker;

namespace TimetableHookApi.Services;

public class FilterDbPersistent(LastReceiveContext context) : IFilterPersistent
{
    private readonly Semaphore _lock = new(1, 1);

    private static T? Try<T, TA>(Func<TA, T> s, TA arg)
    {
        try
        {
            return s(arg);
        }
        catch (Exception)
        {
            return default;
        }
    }

    public HashSet<IClientFilter> GetActiveFilters()
    {
        _lock.WaitOne();
        try
        {
            return context.LastReceiveState
                .Where(e => e.IsActive == true)
                .Select(e => e.FilterCacheKey)
                .AsEnumerable()
                .Select(e =>
                {
                    TimetableClientFilter? tcf = Try(TimetableClientFilter.FromString, e);
                    if (tcf != null)
                        return (IClientFilter)tcf;
                    MetaClientFilter? mtf = Try(MetaClientFilter.FromString, e);
                    if (mtf != null)
                        return mtf;
                    return null;
                })
                .OfType<IClientFilter>()
                .ToHashSet();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async ValueTask<Dictionary<IClientFilter, List<T>>> Restore<T>(IEnumerable<IClientFilter> filtersNumerable)
    {
        HashSet<IClientFilter> filters = filtersNumerable.ToHashSet();
        if (filters.Count <= 0)
            return [];
        HashSet<string> filtersKeys = filters.Select(e => e.CacheKey).ToHashSet();
        Dictionary<IClientFilter, List<T>> states = new();
        _lock.WaitOne();
        try
        {
            List<LastReceiveStateModel> models = await context.LastReceiveState
                .Where(e => filtersKeys.Contains(e.FilterCacheKey))
                .ToListAsync();

            Dictionary<IClientFilter, LastReceiveStateModel?> s = filters
                .ToDictionary(e => e, e => models.FirstOrDefault(m => m.FilterCacheKey == e.CacheKey));
                    
            foreach (var pair in s)
            {
                var model = pair.Value;
                if (model != null && !string.IsNullOrWhiteSpace(model.LastReceive))
                    states[pair.Key] = JsonSerializer.Deserialize<List<T>>(model.LastReceive) ?? [];
                else
                    states[pair.Key] = [];
            }
        }
        finally
        {
            _lock.Release();
        }
        
        return states;
    }

    public async Task Store<T>(IDictionary<IClientFilter, List<T>> filter)
    {
        //key, new sState
        Dictionary<IClientFilter, Task<MemoryStream>> s = filter.ToDictionary(
            e => e.Key, 
            async e =>
            {
                MemoryStream stream = new MemoryStream();
                await JsonSerializer.SerializeAsync(stream, e.Value);
                return stream;
            });
        if (s.Count <= 0)
            return;
        _lock.WaitOne();

        try
        {
            await using var transaction = await context.Database.BeginTransactionAsync();
            HashSet<string> keys = s.Keys.Select(e => e.CacheKey).ToHashSet();
            List<LastReceiveStateModel> models = await context.LastReceiveState
                                              .Where(e => keys.Contains(e.FilterCacheKey))
                                              .ToListAsync();
            Dictionary<IClientFilter, LastReceiveStateModel?> existingModels = s
                .ToDictionary(e => e.Key, e => models.FirstOrDefault(m => m.FilterCacheKey == e.Key.CacheKey));

            foreach (var pair in existingModels)
            {
                var model = pair.Value;
                if (model == null)
                {
                    model = new LastReceiveStateModel
                    {
                        FilterCacheKey = pair.Key.CacheKey,
                        IsActive = true,
                        LastReceive = Encoding.UTF8.GetString((await s[pair.Key]).GetBuffer()).Replace("\0", "")
                    };
                    context.LastReceiveState.Add(model);
                }
                else
                {
                    model.LastReceive = Encoding.UTF8.GetString((await s[pair.Key]).GetBuffer()).Replace("\0", "");
                    context.LastReceiveState.Update(model);
                }
            }
           
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task Activate(IEnumerable<IClientFilter> filter, bool action)
    {
        HashSet<string> filtersKeys = filter.Select(e => e.CacheKey).ToHashSet();
        if (filtersKeys.Count <= 0)
            return;
        _lock.WaitOne();
        await using var transaction = await context.Database.BeginTransactionAsync();
        
        try
        {
            List<LastReceiveStateModel> state = await context.LastReceiveState
                .Where(e => filtersKeys.Contains(e.FilterCacheKey))
                .ToListAsync();
            
            foreach (var stateModel in state)
            {
                stateModel.IsActive = action;
                context.LastReceiveState.Update(stateModel);
            }
            
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        finally
        {
            _lock.Release();
        }
    }
}