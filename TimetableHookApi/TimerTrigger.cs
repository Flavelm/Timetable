using TimetableHookApi.Collector;

namespace TimetableHookApi;

public class TimerTrigger(IChangeCollector collector, IChangeNotifier notifier, IConfiguration configuration) : IHostedService
{
    private Timer _timer;
    private bool _firstRun = true;

    private void DoWork(object? state)
    {
        collector.CollectChanges(default).ConfigureAwait(true).GetAwaiter().GetResult();
            
        if (!_firstRun)
            notifier.NotifyHooks(default).ConfigureAwait(true).GetAwaiter().GetResult();
        else _firstRun = false;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        TimeSpan? delay = configuration.GetValue<TimeSpan?>("DelayBetweenComparisons");
        
        if (!delay.HasValue)
            throw new ArgumentException("Delay between comparisons have not been configured", nameof(delay));
        
        _timer = new(DoWork, null, TimeSpan.Zero, delay.Value);
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _timer.Dispose();
        return Task.CompletedTask;
    }
}