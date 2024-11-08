using TimetableDto.Backend;
using TimetableDto.Hook;
using TimetableDto.Timetable;
using TimetableHookApi.Client;
using TimetableHookApi.Collector.ChangeTracker.Base;

namespace TimetableHookApi.Collector.ChangeTracker;

public class MultipleChangeTracker<T>(
    Func<ITimetableClient, ClientFilter, CancellationToken, IEnumerable<T>> receive,
    StatusReport? report = default,
    IEnumerable<T>? lastUpdate = null,
    IEnumerable<ClientFilter>? filters = null)
    : IChangeTracker<T> where T : ITimetableDto
{
    private readonly Guid _id = Guid.NewGuid();

    public IEnumerable<ClientFilter> Filters { get; set; } = filters ?? [];
    
    public IEnumerable<T> LastReceive
    {
        get
        {
            lock (_currentUpdate)
            {
                return _currentUpdate.AsEnumerable();
            }
        }
    }

    public IUpdate DifferenceWithPast { get; private set; }

    private readonly List<T> _currentUpdate = lastUpdate is {  } ? lastUpdate.ToList() : [];

    public Task<IUpdate> DetectChanges(ITimetableClient client, CancellationToken cancellationToken)
    {
        lock (_currentUpdate)
        {
            List<T> lastReceive = new();
            foreach (var filter in Filters)
            {
                try
                {
                    var rev = receive(client, filter, cancellationToken);
                    lastReceive.AddRange(rev);
                }
                catch (Exception ex)
                {
                    report?.Report(BackendStatus.OtherException, ex);
                }  
            }
        
            DifferenceList<T> result = new(
                lastReceive.FirstOrDefault()?.Type,
                _currentUpdate.Except(lastReceive) //вернёт список групп которые есть в current, но нет в received,
                    .ToList(),
                lastReceive.Except(_currentUpdate)   //вернёт список групп которые есть в received, но нет в current
                    .ToList() 
            );
            _currentUpdate.Clear();
            _currentUpdate.AddRange(lastReceive);
            
            DifferenceWithPast = result;
            return Task.FromResult<IUpdate>(result);
        }
    }

    public bool Equals(IChangeTracker<T>? other)
    {
        return other is MultipleChangeTracker<T> ct && _id.Equals(ct._id);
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
        return _id.GetHashCode();
    }
}