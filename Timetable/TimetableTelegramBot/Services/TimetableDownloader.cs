using System.Collections.ObjectModel;
using Dto.Converters;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Dto.Timetable;
using TimetableTelegramBot.Client;
using TimetableTelegramBot.Telegram;

namespace TimetableTelegramBot.Services;

public class TimetableDownloader(ILogger<TimetableDownloader> logger, TelegramUserNotifier notifier, BackendClient client) : BackgroundService
{
    private readonly object _lock = new();
    private DateTime _lastReceiveTime = DateTime.UnixEpoch;

    public event EventHandler<ReadOnlyCollection<IDto>>? Received;

    public async Task DownloadAsync(CancellationToken cancellationToken)
    {
        lock (_lock)
        {
            TimeSpan difference = DateTime.Now - _lastReceiveTime;
            if (difference < TimeSpan.FromMinutes(1)) //rate limit
                return; 
        }
        
        logger.LogInformation("Refreshing cache");
        
        try
        {
            List<IDto> dtos =
            [
                ..(await client.ReceiveTimetable(cancellationToken))!,
                ..(await client.ReceiveGroups(cancellationToken))!,
                ..(await client.ReceiveTeachers(cancellationToken))!,
                ..(await client.ReceiveRooms(cancellationToken))!,
                ..(await client.ReceiveWeeks(cancellationToken))!
            ];
            
            try
            {
                Received?.Invoke(this, dtos.AsReadOnly());
            }
            catch (Exception e)
            {
                logger.LogError(e, "Error while pushing timetable dto");
                notifier.UnhandledException(e, new UnhandledExceptionEventArgs(e, false));
            }
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error while receiving timetable dto");
            notifier.UnhandledException(e, new UnhandledExceptionEventArgs(e, false));
        }
        finally
        {
            lock (_lock)
            {
                _lastReceiveTime = DateTime.Now;
            }
        }
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        do
        {
            await DownloadAsync(stoppingToken);
            
            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        } while (stoppingToken.IsCancellationRequested == false);
    }

    public override void Dispose()
    {
        base.Dispose();
        Received = null;
    }
}
