using System.Collections.ObjectModel;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TimetableDto.Hook;
using TimetableDto.Timetable;
using TimetableTelegramBot.Client;
using TimetableTelegramBot.Telegram;

namespace TimetableTelegramBot.Backend;

public class BackendCacheRefresher(ILogger<BackendCacheRefresher> logger, TelegramUserNotifier notifier, BackendClient client) : BackgroundService, IBackendResponseCache
{
    private readonly List<ITimetableDto> _timetableDtos = new();

    private DateTime _lastReceiveTime = DateTime.UnixEpoch;
    
    private List<ITimetableDto> TimetableDtosSync
    {
        get
        {
            lock (_timetableDtos)
                return _timetableDtos;
        }
    }

    public ReadOnlyCollection<TimetableLessonDto> Timetable => TimetableDtosSync
        .Where(td => td.Type is DtoType.Timetable)
        .Select(td => (TimetableLessonDto)td)
        .ToList().AsReadOnly();

    public ReadOnlyCollection<GroupDto> Groups => TimetableDtosSync
        .Where(td => td.Type is DtoType.Group)
        .Select(td => (GroupDto)td)
        .ToList().AsReadOnly();

    public ReadOnlyCollection<TeacherDto> Teachers => TimetableDtosSync
        .Where(td => td.Type is DtoType.Teacher)
        .Select(td => (TeacherDto)td)
        .ToList().AsReadOnly();
    
    public ReadOnlyCollection<RoomDto> Rooms => TimetableDtosSync
        .Where(td => td.Type is DtoType.Room)
        .Select(td => (RoomDto)td)
        .ToList().AsReadOnly();
    
    public ReadOnlyCollection<WeekDto> Weeks => TimetableDtosSync
        .Where(td => td.Type is DtoType.Week)
        .Select(td => (WeekDto)td)
        .ToList().AsReadOnly();

    public async Task RefreshCacheAsync(CancellationToken cancellationToken)
    {
        lock (_timetableDtos)
        {
            TimeSpan difference = DateTime.Now - _lastReceiveTime;
            if (difference < TimeSpan.FromMinutes(5)) //rate limit
                return; 
        }
        
        logger.LogInformation("Refreshing cache");
        
        List<ITimetableDto> dtos = new();

        try
        {
            dtos =
            [
                ..(await client.ReceiveTimetable(cancellationToken))!,
                ..(await client.ReceiveGroups(cancellationToken))!,
                ..(await client.ReceiveTeachers(cancellationToken))!,
                ..(await client.ReceiveRooms(cancellationToken))!
            ];
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error while receiving timetable");
            notifier.UnhandledException(e, new UnhandledExceptionEventArgs(e, false));
            return;
        }
        finally
        {
            _lastReceiveTime = DateTime.Now;
        }

        lock (_timetableDtos)
        {
            _timetableDtos.Clear();
            _timetableDtos.AddRange(dtos);
        }
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        do
        {
            await RefreshCacheAsync(stoppingToken);
            
            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        } while (stoppingToken.IsCancellationRequested == false);
    }
}