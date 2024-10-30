namespace TimetableHookApi.Collector;

public interface IChangeNotifier
{
    public Task NotifyHooks(CancellationToken cancellationToken);
}