using TimetableHookApi.Client.Filter;

namespace TimetableHookApi.Services;

public interface IChangeTrackerReceiver
{
    public Task<IEnumerable<T>> ReceiveAsync<T>(IClientFilter filter, CancellationToken cancellationToken);
}