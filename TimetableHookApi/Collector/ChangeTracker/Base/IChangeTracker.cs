using TimetableDto.Hook;
using TimetableDto.Timetable;
using TimetableHookApi.Client;

namespace TimetableHookApi.Collector.ChangeTracker.Base;

public interface IChangeTracker<out T> where T : ITimetableDto
{
    public IEnumerable<T> LastReceive { get; }
    public IUpdate DifferenceWithPast { get; }
    public Task<IUpdate> DetectChanges(ITimetableClient client, CancellationToken cancellationToken);
}