using TimetableHookApi.Client.Filter;
using TimetableHookApi.Models.Abstracts;
using TimetableHookApi.Models.Timetable;
using TimetableHookApi.Services;

namespace TimetableHookApi.Models.ChangeTracker;

public class SingleChangeTracker<T>(
    IChangeTrackerReceiver receiver,
    IClientFilter filter,
    IEnumerable<T>? lastReceiveState = null)
    : IChangeTracker<T>
    where T : IEquatable<T>, IDtoTransformable
{
    private readonly Mutex _mutex = new();

    public IClientFilter Filter { get; } = filter;
    public IEnumerable<T> LastReceive { get; private set; } = lastReceiveState ?? [];

    public async Task<DifferenceList<T>> DetectChanges(CancellationToken cancellationToken)
    {
        var receive = await receiver.ReceiveAsync<T>(Filter, cancellationToken).WaitAsync(cancellationToken);
        if (receive == null)
            throw new ArgumentException("Generic type is not match with filter");
        var lastReceive = receive.ToList();
        
        _mutex.WaitOne();
        DifferenceList<T> result = new(
            LastReceive.Except(lastReceive).ToList(),
            lastReceive.Except(LastReceive).ToList()
        );
        
        LastReceive = lastReceive.AsReadOnly();
        _mutex.ReleaseMutex();
        
        return result;
    }
    
    public async Task<IDifferenceList> DetectUntypedChanges(CancellationToken cancellationToken) => await DetectChanges(cancellationToken);

    public bool Equals(IChangeTracker<T>? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        if (other.GetType() != GetType()) return false;
        return other is SingleChangeTracker<T> ct && Filter.Equals(ct.Filter);
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((SingleChangeTracker<T>)obj);
    }

    public override int GetHashCode()
    {
        return Filter.GetHashCode();
    }
}
