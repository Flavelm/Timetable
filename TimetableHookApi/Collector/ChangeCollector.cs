using System.Collections;
using System.Collections.ObjectModel;
using System.Text.Json;
using TimetableDto.Backend;
using TimetableDto.Hook;
using TimetableDto.Timetable;
using TimetableHookApi.Client;
using TimetableHookApi.Collector.ChangeTracker;
using TimetableHookApi.Collector.ChangeTracker.Base;
using TimetableHookApi.Collector.Models;

namespace TimetableHookApi.Collector;

public class ChangeCollector : IChangeCollector, IChangeNotifier
{
    private readonly object _lock = new(); //For _receiveTasks, _timetable and _filters
    
    private readonly ILogger<ChangeCollector> _logger;
    private readonly HookClient _hookClient;
    private readonly TimetableClient _client;
    private readonly IConfiguration _configuration;
    
    private readonly IChangeTracker<GroupDto> _groupsChangeTracker;
    private readonly IChangeTracker<RoomDto> _roomsChangeTracker;
    private readonly IChangeTracker<TeacherDto> _teachersChangeTracker;
    private readonly IChangeTracker<WeekDto> _weeksChangeTracker;
    private readonly List<IChangeTracker<ITimetableDto>> _metaChangeTrackers;
    
    private readonly HashSet<ClientFilter> _filters;

    private HashSet<TimetableLessonDto> _timetable;

    private MultipleChangeTracker<TimetableLessonDto> _timetableChangeTracker;

    private List<Task<IUpdate>> _receiveTasks;

    private StatusReport _statusReport;

    public string TimetableCache { get; private set; }

    public ReadOnlyCollection<TimetableLessonDto> Timetable =>
        Synchronize(_timetable, hs => hs.ToList().AsReadOnly());
    public ReadOnlyCollection<GroupDto> Groups =>
        Synchronize(_groupsChangeTracker, ct => ct.LastReceive.ToList().AsReadOnly());
    public ReadOnlyCollection<TeacherDto> Teachers =>
        Synchronize(_teachersChangeTracker, ct => ct.LastReceive.ToList().AsReadOnly());
    public ReadOnlyCollection<RoomDto> Rooms =>
        Synchronize(_roomsChangeTracker, ct => ct.LastReceive.ToList().AsReadOnly());
    public ReadOnlyCollection<WeekDto> Weeks =>
        Synchronize(_weeksChangeTracker, ct => ct.LastReceive.ToList().AsReadOnly());

    public ChangeCollector(ILogger<ChangeCollector> logger, HookClient hookClient, TimetableClient client, IConfiguration configuration, StatusReport statusReport)
    {
        _logger = logger;
        _hookClient = hookClient;
        _client = client;
        _configuration = configuration;

        int? weeksCount = _configuration.GetValue<int?>("WeeksCheckCount");
        if (!weeksCount.HasValue)
            throw new ApplicationException("Weeks check count is required.");
        _filters = new();

        _groupsChangeTracker = new SingleChangeTracker<GroupDto>((tc, ct) => tc.ReceiveGroups(ct).ConfigureAwait(true).GetAwaiter().GetResult());
        _roomsChangeTracker = new SingleChangeTracker<RoomDto>((tc, ct) => tc.ReceiveRooms(ct).ConfigureAwait(true).GetAwaiter().GetResult());
        _teachersChangeTracker = new SingleChangeTracker<TeacherDto>((tc, ct) => tc.ReceiveTeachers(ct).ConfigureAwait(true).GetAwaiter().GetResult());
        _weeksChangeTracker = new SingleChangeTracker<WeekDto>((tc, ct) => tc.ReceiveWeeks(ct).ConfigureAwait(true).GetAwaiter().GetResult());
        
        _metaChangeTrackers = [_groupsChangeTracker, _roomsChangeTracker, _teachersChangeTracker, _weeksChangeTracker];

        _timetableChangeTracker = new MultipleChangeTracker<TimetableLessonDto>(
            (tc, f, ct) => tc.ReceiveTimetableBy(f, ct).ConfigureAwait(true).GetAwaiter().GetResult(),
            statusReport); //TODO Add load current
        
        _receiveTasks = [];
        _statusReport = statusReport;
    }

    private R Synchronize<T, R>(T t, Func<T, R> func)
    {
        lock (_lock)
        {
            return func(t);
        }
    } 

    private void UpdateFilters(List<IUpdate> updates)
    {
        _logger.LogInformation("Trackers update requested");
        DifferenceList<WeekDto> weekDifference = new(DtoType.Week);

        foreach (var update in updates)
        {
            _logger.LogDebug("Update type: {}", update.Type);
            switch (update)
            {
                case DifferenceList<WeekDto> { Type: DtoType.Week } detectedDifference:
                    _logger.LogInformation("New weeks: {count}", detectedDifference.Added.Count);
                    weekDifference.Apply(detectedDifference);
                    break;
            }
        }
        
        _logger.LogInformation("New total weeks received: {count}", weekDifference.Added.Count);

        int? weeksCheckCount = _configuration.GetValue<int?>("WeeksCheckCount");
        _logger.LogInformation("Number of weeks tracked {}", weeksCheckCount);
        List<WeekDto> latestWeeks = _weeksChangeTracker.LastReceive.ToList().Slice(0, weeksCheckCount ?? 2); //TODO Make normal
        DateRange trackingDateRange = new DateRange(latestWeeks.Last().StartWeek, latestWeeks.First().EndWeek);
        
        List<ClientFilter> newFilters = new();
        
        foreach (var weekDto in weekDifference.Added.Cast<WeekDto>())
        {
            if (trackingDateRange.IsInRange(weekDto.StartWeek))
            {
                foreach (var groupDto in _groupsChangeTracker.LastReceive.ToList())
                    newFilters.Add(ClientFilter.ByGroup(groupDto, weekDto));
                foreach (var roomDto in _roomsChangeTracker.LastReceive.ToList())
                    newFilters.Add(ClientFilter.ByRoom(roomDto, weekDto));
                foreach (var teacherDto in _teachersChangeTracker.LastReceive.ToList())
                    newFilters.Add(ClientFilter.ByTeacher(teacherDto, weekDto));
            }
        }
        
        _logger.LogInformation("New trackers created: {count}", newFilters.Count);
        _logger.LogInformation("Deleting trackers");

        HashSet<ClientFilter> forRemove = new();
        
        foreach (var filter in _filters)
        {
            WeekDto weekDto = filter.WeekDto;
            if (!trackingDateRange.IsInRange(weekDto.StartWeek))
                forRemove.Add(filter);
            else if (weekDifference.Removed.Contains(weekDto))
                forRemove.Add(filter);
        }
        
        _filters.RemoveWhere(f => forRemove.Contains(f));
        foreach (var receiverFilter in newFilters) _filters.Add(receiverFilter);
        
        _logger.LogInformation("Trackers updated. New: {}, Removed: {}, Total: {}", newFilters.Count, forRemove.Count, newFilters.Count);
    }

    private Task<IUpdate>[] HitTrackers(IEnumerable<IChangeTracker<ITimetableDto>> trackers, int count, CancellationToken cancellationToken)
    {
        Task<IUpdate>[] receiveTasks = new Task<IUpdate>[count];

        int i = 0;
        foreach (var changeTracker in trackers)
        {
            try
            {
                receiveTasks[i] = changeTracker.DetectChanges(_client, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to detect changes");
                _statusReport.Report(BackendStatus.OtherException);
            }

            i++;
        }
        
        Task.WaitAll(receiveTasks.Cast<Task>().ToArray(), cancellationToken);
        return receiveTasks;
    }

    public Task CollectChanges(CancellationToken cancellationToken)
    {
        DateTime start = DateTime.Now;

        lock (_lock)
        {
            Task<IUpdate>[] metaTrackersUpdateTasks = HitTrackers(_metaChangeTrackers, _metaChangeTrackers.Count, cancellationToken);

            Task.WaitAll(metaTrackersUpdateTasks.Cast<Task>().ToArray(), cancellationToken);

            UpdateFilters(metaTrackersUpdateTasks.Select(t => t.Result).ToList());
     
            var byGroup = _filters.Where(e => e is { GroupId: not null }).ToArray();
            _timetableChangeTracker.Filters = byGroup;
            _logger.LogInformation("Downloading changes (byGroupTrackers: {})", byGroup.Length);
            Task<IUpdate> task = _timetableChangeTracker.DetectChanges(_client, cancellationToken);

            task.Wait(cancellationToken);
        
            var hs = _timetableChangeTracker.LastReceive.ToHashSet();
            if (hs.Count != _timetableChangeTracker.LastReceive.Count(_ => true))
                throw new InvalidCastException("What???");
            
            TimetableCache = JsonSerializer.Serialize(_timetable = hs);

            _receiveTasks = [..metaTrackersUpdateTasks, task];
            
            _logger.LogInformation("Milliseconds spent on receiving {}", (DateTime.Now - start).TotalMilliseconds);
        }
        
        return Task.CompletedTask;
    }

    public async Task NotifyHooks(CancellationToken cancellationToken)
    {
        var start = DateTime.Now;
        List<string> changes = new();
        
        lock (_lock)
        {
            foreach (var task in _receiveTasks)
            {
                if (task.IsCompletedSuccessfully)
                {
                    changes.Add(JsonSerializer.Serialize(task.Result));
                }
                else
                {
                    _logger.LogError("Error while processing task: {}", task.Exception);
                }
            }
            _receiveTasks.Clear();
        }
        
        await _hookClient.BroadcastToHooks(changes.ToArray(), cancellationToken);
        
        _logger.LogInformation("Milliseconds spent on sending {}", (DateTime.Now - start).TotalMilliseconds);
    }
}