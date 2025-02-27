using Microsoft.Extensions.Caching.Distributed;
using TimetableHookApi.Client.Filter;
using TimetableHookApi.Models.ChangeTracker;

namespace TimetableHookApi.Services.ChangeTracker;

public class ChangeTrackerFactory(IDistributedCache cache, IServiceProvider serviceProvider) : IChangeTrackerFactory, IAsyncDisposable
{
    private readonly Dictionary<Type, object> _typed = new();
    
    public IChangeTracker<T> Create<T>(params IClientFilter[] filters) where T : IEquatable<T>
    {
        Type tType = typeof(T);
        lock (_typed)
        {
            if (_typed.TryGetValue(tType, out var oChangeTracker))
            {
                if (oChangeTracker is TypedChangeTrackerFactory<T> fChangeTrackerFactory)
                    return fChangeTrackerFactory.Create(filters);
                throw new Exception("What?");
            }

            var changeTrackerFactory = new TypedChangeTrackerFactory<T>(cache, serviceProvider);
        
            _typed[tType] = changeTrackerFactory;

            var trackers = changeTrackerFactory.Create(filters);
            
            return trackers;
        }
    }

    public async ValueTask DisposeAsync()
    {
        List<ValueTask> disposables;
        lock (_typed)
        {
            disposables = _typed.Values
                .OfType<IAsyncDisposable>()
                .Select(e => e.DisposeAsync())
                .ToList();
        }
        
        foreach (var task in disposables)
            await task;
    }
}