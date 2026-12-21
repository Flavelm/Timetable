using TimetableHookApi.Models.Abstracts;

namespace TimetableHookApi.Models.ChangeTracker;

public interface IChangeTracker
{
    public Task<IDifferenceList> DetectUntypedChanges(CancellationToken cancellationToken);
}

public interface IChangeTracker<T> : IEquatable<IChangeTracker<T>>, IChangeTracker where T : IEquatable<T>, IDtoTransformable
{
    public IEnumerable<T> LastReceive { get; }
    public Task<DifferenceList<T>> DetectChanges(CancellationToken cancellationToken);
}