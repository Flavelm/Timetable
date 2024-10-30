using TimetableHookApi.Collector;

namespace TimetableHookApi;

public class TimerTrigger(IChangeCollector collector, IChangeNotifier notifier, IConfiguration configuration) : BackgroundService
{
    private bool _firstRun = true;
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        do
        {
            TimeSpan? delay = configuration.GetValue<TimeSpan?>("DelayBetweenComparisons");
            
            if (!delay.HasValue)
                throw new ArgumentException("Delay between comparisons have not been configured", nameof(delay));
            
            await collector.CollectChanges(stoppingToken);
            
            if (!_firstRun)
                await notifier.NotifyHooks(stoppingToken);
            else _firstRun = false;
            
            await Task.Delay(delay.Value, stoppingToken);
        } while (stoppingToken.IsCancellationRequested is false);
    }
}