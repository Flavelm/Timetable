using Microsoft.Extensions.Options;
using Time.Options;

namespace Time.Service;

public class PeriodicScriptUpdateService(
    ILogger<PeriodicScriptUpdateService> logger,
    IScriptProvider scriptProvider,
    IOptions<TimetableClientOptions> options
    ) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (options.Value.UpdatePeriod == TimeSpan.Zero)
        {
            logger.LogWarning("Time for update not specified, exiting periodic update");
            return;
        }

        while (true)
        {
            if (stoppingToken.IsCancellationRequested)
                break;
            try
            {
                await scriptProvider.TryUpdateScriptAsync();
            }
            catch (Exception e)
            {
                logger.LogError(e, "Unable update script");
            }
            await Task.Delay(options.Value.UpdatePeriod.Value, stoppingToken);
        }
    }
}