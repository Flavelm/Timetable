using TimetableHookApi.Models.ChangeTracker;

namespace TimetableHookApi.Client;

public interface IHookClient
{
    public Task SendChanges(IDifferenceList[] difference, CancellationToken cancellationToken);
}