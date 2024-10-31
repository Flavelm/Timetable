using System.Collections.ObjectModel;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TimetableDto.Hook;
using TimetableDto.Timetable;
using TimetableTelegramBot.Client;

namespace TimetableTelegramBot.Backend;

public class BackendCacheRefresher(ILogger<BackendCacheRefresher> logger, BackendClient client) : BackgroundService, IBackendResponseCache
{
    private readonly List<ITimetableDto> _timetableDtos = new();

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
        .Where(td => td.Type is DtoType.Groups)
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


    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        do
        {
            List<ITimetableDto> dtos = new();

            try
            {
                dtos.AddRange(await client.ReceiveTimetable(stoppingToken));
                dtos.AddRange(await client.ReceiveGroups(stoppingToken));
                dtos.AddRange(await client.ReceiveTeachers(stoppingToken));
                dtos.AddRange(await client.ReceiveRooms(stoppingToken));
                dtos.AddRange(await client.ReceiveWeeks(stoppingToken));
            }
            catch (Exception e)
            {
                logger.LogError(e, "Error while receiving timetable");
                continue;
            }
           

            lock (_timetableDtos)
            {
                _timetableDtos.Clear();
                _timetableDtos.AddRange(dtos);
            }
        } while (stoppingToken.IsCancellationRequested == false);
    }
}