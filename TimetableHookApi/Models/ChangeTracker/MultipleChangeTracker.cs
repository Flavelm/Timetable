using TimetableHookApi.Client.Filter;
using TimetableHookApi.Models.Abstracts;

namespace TimetableHookApi.Models.ChangeTracker;

public class MultipleChangeTracker<T> : IChangeTracker<T> where T : IEquatable<T>, IDtoTransformable
{
    private readonly Mutex _mutex = new();

    private readonly List<SingleChangeTracker<T>> _singleChangeTrackers = [];

    public MultipleChangeTracker(List<SingleChangeTracker<T>>? singleTrackers = null)
    {
        SingleTrackers = singleTrackers ?? [];
    }

    public IEnumerable<SingleChangeTracker<T>> SingleTrackers
    {
        get => _singleChangeTrackers;
        set
        {
            Sync(() =>
            {
                Insert(_singleChangeTrackers, value);
            });
            UpdateLastReceiveAsync().ConfigureAwait(true).GetAwaiter().GetResult();
        }
    }

    public IEnumerable<T> LastReceive { get; private set; } = [];
    
    private void Sync(Action func)
    {
        _mutex.WaitOne(); func(); _mutex.ReleaseMutex();
    }

    private void Insert<TE>(List<TE> to, IEnumerable<TE> from)
    {
        to.Clear(); 
        to.AddRange(from);
    }
    
    private async Task UpdateLastReceiveAsync() => Sync(() => LastReceive = _singleChangeTrackers.SelectMany(t => t.LastReceive).ToList());
    
    public async Task<DifferenceList<T>> DetectChanges(CancellationToken cancellationToken)
    {
        _mutex.WaitOne();
        Task<DifferenceList<T>>[] updates = _singleChangeTrackers.Select(e => e.DetectChanges(cancellationToken)).ToArray();
        
        Task.WaitAll(updates.ToArray<Task>(), cancellationToken);

        List<T> lastReceive = _singleChangeTrackers.SelectMany(e => e.LastReceive).ToList();
        
        DifferenceList<T> result = new DifferenceList<T>();
        foreach (var updateResult in updates)
            if (updateResult.Exception is null)
                result.Apply(updateResult.Result);
            else
                throw updateResult.Exception;
        
        LastReceive = lastReceive;
        
        _mutex.ReleaseMutex();
        return result;
    }

    public async Task<IDifferenceList> DetectUntypedChanges(CancellationToken cancellationToken) => await DetectChanges(cancellationToken);

    public async Task<DifferenceList<T>> DetectChangesByFilter(IClientFilter clientFilter, CancellationToken cancellationToken)
    {
        _mutex.WaitOne();
        SingleChangeTracker<T>? sct = _singleChangeTrackers.Find(e => clientFilter.Equals(e.Filter));
        _mutex.ReleaseMutex();
        if (sct is null)
            throw new ArgumentException("The filter must be in the list", nameof(clientFilter));
        DifferenceList<T> result = await sct.DetectChanges(cancellationToken);
        await UpdateLastReceiveAsync();
        return result;
    }
    
    public bool Equals(IChangeTracker<T>? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        if (other.GetType() != GetType()) return false;
        HashSet<SingleChangeTracker<T>> trackers = [];
        Sync(() => trackers = _singleChangeTrackers.ToHashSet());
        var ct = other as MultipleChangeTracker<T>;
        if (ct is null)
            return false;
        bool result = false;
        ct.Sync(() => result = ct._singleChangeTrackers.All(trackers.Contains));
        return result;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((MultipleChangeTracker<T>)obj);
    }

    public override int GetHashCode()
    {
        HashCode code = new();
        foreach (var tracker in _singleChangeTrackers)
            code.Add(tracker);
        return code.ToHashCode();
    }
}