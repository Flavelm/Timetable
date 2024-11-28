using TimetableDto.Backend;
using TimetableHookApi.Collector;

namespace TimetableHookApi;

public class TimerTrigger(StatusReport statusReport, IChangeCollector collector, IChangeNotifier notifier, IConfiguration configuration) : IHostedService
{
    private Timer _timer;
    private bool _firstRun = true;

    private void DoWork(object? state)
    {
        if (state is not CancellationToken ct)
            throw new ArgumentException();

        try
        {
            collector.CollectChanges(ct).ConfigureAwait(true).GetAwaiter().GetResult();

            if (!_firstRun)
                notifier.NotifyHooks(ct).ConfigureAwait(true).GetAwaiter().GetResult();
            else _firstRun = false;
        }
        catch (Exception e)
        {
            statusReport.Report(BackendStatus.OtherException, e);
        }
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        TimeSpan? delay = configuration.GetValue<TimeSpan?>("DelayBetweenComparisons");
        
        if (!delay.HasValue)
            throw new ArgumentException("Delay between comparisons have not been configured", nameof(delay));
        
        _timer = new(DoWork, cancellationToken, TimeSpan.Zero, delay.Value);
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _timer.Dispose();
        return Task.CompletedTask;
    }
}