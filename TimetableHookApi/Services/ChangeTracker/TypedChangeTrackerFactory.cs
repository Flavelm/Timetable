using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using TimetableHookApi.Client.Filter;
using TimetableHookApi.Models.ChangeTracker;

namespace TimetableHookApi.Services.ChangeTracker;

internal class TypedChangeTrackerFactory<T>(IDistributedCache cache, IServiceProvider serviceProvider) : IAsyncDisposable where T : IEquatable<T>
{
    private Dictionary<IClientFilter, SingleChangeTracker<T>> _trackers = new();
    
    public IChangeTracker<T> Create(params IClientFilter[] filters)
    {
        //TODO: How to run multiple instances?

        if (filters is null or { Length: 0 }) 
            throw new ArgumentNullException(nameof(filters));

        List<Task<SingleChangeTracker<T>>> trackers = filters
            .Select(ToTracker)
            .ToList();
        
        if (trackers.Count <= 1)
            return trackers.First().ConfigureAwait(true).GetAwaiter().GetResult();
        
        Task.WaitAll(trackers.ToArray<Task>());
        
        return new MultipleChangeTracker<T>(trackers.Select(e => e.Result).ToList());
    }
    
    private async Task<SingleChangeTracker<T>> ToTracker(IClientFilter filter)
    {
        lock (_trackers)
        {
            if (_trackers.TryGetValue(filter, out var value))
                return value;
        }
            
        byte[]? bState = await cache.GetAsync(filter.CacheKey);
        var result = await FromState(filter, bState);

        _ = Task.Run(() =>
        {
            lock (_trackers) _trackers[filter] = result;
        });
            
        return result;
    }
    
    private async Task<SingleChangeTracker<T>> FromState(IClientFilter filter, byte[]? bState)
    {
        IChangeTrackerReceiver receiver = serviceProvider.GetRequiredService<IChangeTrackerReceiver>();
        
        if (bState is null or { Length: <= 0 })
            return new SingleChangeTracker<T>(receiver, filter, []);

        IEnumerable<T>? state = await JsonSerializer.DeserializeAsync<List<T>>(new MemoryStream(bState));

        return new SingleChangeTracker<T>(receiver, filter, state);
    }
    
    private async Task SaveToCache(string key, SingleChangeTracker<T> singleChangeTracker)
    {
        var copy = singleChangeTracker.LastReceive.ToArray();
        string sState = JsonSerializer.Serialize(copy);
        byte[] bState = Encoding.UTF8.GetBytes(sState);
        await cache.SetAsync(key, bState);
    }

    public async ValueTask DisposeAsync()
    {
        Task[] cacheInsert = [];
        lock (_trackers)
        {
            cacheInsert = _trackers
                .Select(e => SaveToCache(e.Key.CacheKey, e.Value))
                .ToArray();
        }
        await Task.WhenAll(cacheInsert);
    }
}   