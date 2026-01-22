using Delta.Client;

namespace Delta.Services;

public class TimerTrigger(
    ILogger<TimerTrigger> logger,
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration
    ) : IHostedService
{
    private Timer _timer;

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
                
                collector.Collect().Wait(ct);
            }
            
            logger.LogInformation("Milliseconds spent on task {}", (DateTime.Now - start).TotalMilliseconds);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Exception while collecting changes");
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