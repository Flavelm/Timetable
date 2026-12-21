using TimetableHookApi.Client.Filter;
using TimetableHookApi.Models.Abstracts;
using TimetableHookApi.Models.ChangeTracker;

namespace TimetableHookApi.Services.ChangeTracker;

internal class TypedChangeTrackerFactory<T>(IFilterPersistent cache, IServiceProvider serviceProvider) : IAsyncDisposable where T : IEquatable<T>, IDtoTransformable
{
    private readonly Dictionary<IClientFilter, SingleChangeTracker<T>> _trackers = new();
    
    public async ValueTask<IChangeTracker<T>> CreateAsync(params IClientFilter[] filters)
    {
        //TODO: How to run multiple instances?

        if (filters is null or { Length: 0 }) 
            throw new ArgumentNullException(nameof(filters));
        
        IChangeTrackerReceiver receiver = serviceProvider.GetRequiredService<IChangeTrackerReceiver>();

        Dictionary<IClientFilter, List<T>> states = await cache.Restore<T>(filters);

        SingleChangeTracker<T> GetChangeTracker(KeyValuePair<IClientFilter, List<T>> pair)
        {
            if (_trackers.TryGetValue(pair.Key, out var value))
                return value;
            var ct = new SingleChangeTracker<T>(receiver, pair.Key, pair.Value);
            lock (_trackers)
                _trackers[pair.Key] = ct;
            return ct;
        }
        
        if (states.Count == 1)
        {
            return GetChangeTracker(states.First());
        }

        return new MultipleChangeTracker<T>(states.Select(GetChangeTracker).ToList());
    }
    
    public async ValueTask DisposeAsync()
    {
        Task cacheInsert;
        lock (_trackers)
        {
            cacheInsert = cache.Store(
                _trackers.ToDictionary(e => e.Key, e => e.Value.LastReceive.ToList())
                );
        }
        await cacheInsert;
    }
}   