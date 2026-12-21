using Delta.Client;

namespace Delta.Services;

public class TimerTrigger(
    ILogger<TimerTrigger> logger,
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration
    ) : IHostedService, IDisposable
{
    private Timer? _timer;
    private TimeSpan _delay;
    private CancellationTokenSource? _cts;

    private void DoWork(object? state)
    {
        if (state is not CancellationToken ct)
            throw new ArgumentException();

        try
        {
            DateTime start = DateTime.Now;

            using (var scope = scopeFactory.CreateScope())
            {
                var collector = scope.ServiceProvider.GetRequiredService<IChangeCollector>();
                
                collector.Collect(cancellationToken: ct).Wait(ct);
            }
            
            logger.LogInformation("Milliseconds spent on task {}", (DateTime.Now - start).TotalMilliseconds);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            logger.LogInformation("Change collection was canceled.");
        }
        catch (Exception e)
        {
            logger.LogError(e, "Exception while collecting changes");
        }
        finally
        {
            if (!ct.IsCancellationRequested)
            {
                try
                {
                    _timer?.Change(_delay, Timeout.InfiniteTimeSpan);
                }
                catch (ObjectDisposedException)
                {
                    // The service is stopping and timer has been disposed.
                }
            }
        }
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        TimeSpan? delay = configuration.GetValue<TimeSpan?>("DelayBetweenComparisons");
        
        if (!delay.HasValue)
            throw new ArgumentException("Delay between comparisons have not been configured", nameof(delay));
        
        _delay = delay.Value;
        _cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _timer = new Timer(DoWork, _cts.Token, Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
        _timer.Change(TimeSpan.Zero, Timeout.InfiniteTimeSpan);
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _cts?.Cancel();
        _timer?.Change(Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
        _timer?.Dispose();
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _cts?.Cancel();
        _cts?.Dispose();
        _timer?.Dispose();
    }
}