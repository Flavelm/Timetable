using Dto.Backend;
using TimetableHookApi.Client;

namespace TimetableHookApi.Services;

public class TimerTrigger(
    ILogger<TimerTrigger> logger,
    StatusReport statusReport,
    IHookClient client,
    //ILessonRepositoryClient lessonRepositoryClient,
    IChangeCollector collector,
    IConfiguration configuration
    ) : IHostedService
{
    private Timer _timer;
    private bool _firstRun = true;

    private void DoWork(object? state)
    {
        if (state is not CancellationToken ct)
            throw new ArgumentException();

        try
        {
            var changes = collector.CollectAllChanges(ct);

            changes.Wait(ct);

            if (!_firstRun)
            {
                DateTime start = DateTime.Now;
                
                //lessonRepositoryClient.PushDifferencesAsync(changes.Result, ct).Wait(ct);
                client.SendChanges(changes.Result.ToArray(), ct).Wait(ct);
                
                logger.LogInformation("Milliseconds spent on sending {}", (DateTime.Now - start).TotalMilliseconds);
            }
            else
            {
                _firstRun = false;
            }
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
