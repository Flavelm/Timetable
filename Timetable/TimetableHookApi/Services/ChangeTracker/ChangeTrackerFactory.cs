using TimetableHookApi.Client.Filter;
using TimetableHookApi.Models.Abstracts;
using TimetableHookApi.Models.ChangeTracker;

namespace TimetableHookApi.Services.ChangeTracker;

public class ChangeTrackerFactory(IFilterPersistent cache, IServiceProvider serviceProvider) : IChangeTrackerFactory, IAsyncDisposable
{
    private readonly Dictionary<Type, object> _typed = new();
    
    public ValueTask<IChangeTracker<T>> CreateAsync<T>(params IClientFilter[] filters) where T : IEquatable<T>, IDtoTransformable
    {
        Type tType = typeof(T);
        lock (_typed)
        {
            if (_typed.TryGetValue(tType, out var oChangeTracker))
            {
                if (oChangeTracker is TypedChangeTrackerFactory<T> fChangeTrackerFactory)
                    return fChangeTrackerFactory.CreateAsync(filters);
                throw new Exception("What?");
            }

            var changeTrackerFactory = new TypedChangeTrackerFactory<T>(cache, serviceProvider);
        
            _typed[tType] = changeTrackerFactory;
            
            return changeTrackerFactory.CreateAsync(filters);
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