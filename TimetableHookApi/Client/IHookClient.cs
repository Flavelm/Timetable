namespace TimetableHookApi.Client;

public interface IHookClient
{
    public Task BroadcastToHooks(string[] serializedChanges, CancellationToken cancellationToken);
}