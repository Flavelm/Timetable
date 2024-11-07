using System.Collections.ObjectModel;
using TimetableDto.Hook;
using TimetableDto.Timetable;
using TimetableHookApi.Client;
using TimetableHookApi.Collector.ChangeTracker.Base;

namespace TimetableHookApi.Collector.ChangeTracker;

public class SingleChangeTracker<T>(Func<ITimetableClient, CancellationToken, IEnumerable<T>> receive, IEnumerable<T>? lastUpdate = null) : IChangeTracker<T> where T : ITimetableDto
{
    private readonly Guid _id = Guid.NewGuid();
    
    public IEnumerable<T> LastReceive { get; private set; } = new ReadOnlyCollection<T>([]);
    public IUpdate DifferenceWithPast { get; private set; }

    private readonly List<T> _currentUpdate = lastUpdate is { } ? lastUpdate.ToList() : [];

    public async Task<IUpdate> DetectChanges(ITimetableClient client, CancellationToken cancellationToken)
    {
        LastReceive = receive(client, cancellationToken).ToList().AsReadOnly();
        lock (_currentUpdate)
        {
            DifferenceList<T> result = new(
                LastReceive.FirstOrDefault()?.Type,
                _currentUpdate.Except(LastReceive)
                    .ToList(), //вернёт список групп которые есть в current, но нет в received,
                LastReceive.Except(_currentUpdate)
                    .ToList() //вернёт список групп которые есть в received, но нет в current
            );
            _currentUpdate.Clear();
            _currentUpdate.AddRange(LastReceive);
            DifferenceWithPast = result;
            return result;
        }
    }

    public bool Equals(IChangeTracker<T>? other)
    {
        return other is SingleChangeTracker<T> ct && _id.Equals(ct._id);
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
        return _id.GetHashCode();
    }
}
