using System.Collections.ObjectModel;
using TimetableDto.Backend;
using TimetableHookApi.Client.Filter;
using TimetableHookApi.Models;
using TimetableHookApi.Models.ChangeTracker;
using TimetableHookApi.Models.Timetable;
using TimetableHookApi.Services.ChangeTracker;
using DtoType = TimetableDto.Hook.DtoType;

namespace TimetableHookApi.Services;

public class ChangeCollector : IChangeCollector
{
    private readonly object _lock = new(); //For _receiveTasks, _timetable and _filters
    
    private readonly ILogger<ChangeCollector> _logger;
    private readonly IConfiguration _configuration;

    private readonly IServiceScopeFactory _scopeFactory;
    
    private readonly HashSet<TimetableClientFilter> _filters;
    
    private StatusReport _statusReport;

    public ReadOnlyCollection<LessonModel> Timetable { get; private set; }
    public ReadOnlyCollection<GroupModel> Groups { get; private set; }
    public ReadOnlyCollection<TeacherModel> Teachers { get; private set; }
    public ReadOnlyCollection<RoomModel> Rooms { get; private set; }
    public ReadOnlyCollection<WeekModel> Weeks { get; private set; }

    public ChangeCollector(
        ILogger<ChangeCollector> logger,
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        StatusReport statusReport)
    {
        _logger = logger;
        _configuration = configuration;
        _scopeFactory = scopeFactory;

        int? weeksCount = _configuration.GetValue<int?>("WeeksCheckCount");
        if (!weeksCount.HasValue)
            throw new ApplicationException("Weeks check count is required.");
        _filters = new();
        
        _statusReport = statusReport;
        
        Timetable = new ReadOnlyCollection<LessonModel>([]);
        Groups = new ReadOnlyCollection<GroupModel>([]);
        Teachers = new ReadOnlyCollection<TeacherModel>([]);
        Rooms = new ReadOnlyCollection<RoomModel>([]);
        Weeks = new ReadOnlyCollection<WeekModel>([]);
    }

    private void UpdateFilters(List<DifferenceList<WeekModel>> updates, ChangeTrackerBundle bundle)
    {
        _logger.LogDebug("Trackers update requested");
        DifferenceList<WeekModel> weekDifference = new();
        
        foreach (var update in updates)
        {
            _logger.LogTrace("Update type: {}", update.GetType().Name);
            _logger.LogDebug("New weeks: {count}", update.Added.Count);
            weekDifference.Apply(update);
        }
        
        _logger.LogInformation("New total weeks received: {count}", weekDifference.Added.Count);

        int? weeksCheckCount = _configuration.GetValue<int?>("WeeksCheckCount");
        List<WeekModel> latestWeeks = bundle.WeekTracker.LastReceive.ToList().Slice(0, weeksCheckCount ?? 2);
        DateRangeModel trackingDateRange = new DateRangeModel(latestWeeks.Last().StartWeek, latestWeeks.First().EndWeek);
        
        List<TimetableClientFilter> newFilters = new();
        
        foreach (var weekDto in weekDifference.Added)
        {
            if (trackingDateRange.IsInRange(weekDto.StartWeek))
            {
                foreach (var groupDto in bundle.GroupTracker.LastReceive.ToList())
                    newFilters.Add(TimetableClientFilter.ByGroup(groupDto, weekDto));
                foreach (var roomDto in bundle.RoomTracker.LastReceive.ToList())
                    newFilters.Add(TimetableClientFilter.ByRoom(roomDto, weekDto));
                foreach (var teacherDto in bundle.TeacherTracker.LastReceive.ToList())
                    newFilters.Add(TimetableClientFilter.ByTeacher(teacherDto, weekDto));
            }
        }
        
        HashSet<TimetableClientFilter> forRemove = new();
        
        foreach (var filter in _filters)
        {
            var week = filter.Week;
            if (!trackingDateRange.IsInRange(week.StartWeek))
                forRemove.Add(filter);
            else if (weekDifference.Removed.Contains(week))
                forRemove.Add(filter);
        }
        
        _filters.RemoveWhere(f => forRemove.Contains(f));
        foreach (var receiverFilter in newFilters) _filters.Add(receiverFilter);
        
        _logger.LogInformation("Filters updated. New: {}, Removed: {}, Total: {}", newFilters.Count, forRemove.Count, _filters.Count);
    }

    public async Task<List<IDifferenceList>> CollectChanges(TimetableClientFilter clientFilter, CancellationToken cancellationToken)
    {
        if (!_filters.Contains(clientFilter))
            throw new ArgumentException("Filter not exists!!!");
        
        using IServiceScope scope = _scopeFactory.CreateScope();
        var provider = scope.ServiceProvider;
        var trackerFactory = provider.GetRequiredService<IChangeTrackerFactory>();
        
        IChangeTracker<LessonModel> tracker = trackerFactory.Create<LessonModel>(clientFilter);
        return [await tracker.DetectUntypedChanges(cancellationToken)];
    }

    public Task<List<IDifferenceList>> CollectAllChanges(CancellationToken cancellationToken)
    {
        DateTime start = DateTime.Now;

        lock (_lock)
        {
            AsyncServiceScope scope = _scopeFactory.CreateAsyncScope();
            var provider = scope.ServiceProvider;
            var trackerFactory = provider.GetRequiredService<IChangeTrackerFactory>();

            var bundle = new ChangeTrackerBundle(trackerFactory);

            Task<IDifferenceList>[] metaTrackersUpdateTasks = bundle.MetaTrackers
                .Select(e => e.DetectUntypedChanges(cancellationToken))
                .ToArray();
            _logger.LogInformation("Downloading meta changes {}", metaTrackersUpdateTasks.Length);

            Task.WaitAll(metaTrackersUpdateTasks.ToArray<Task>(), cancellationToken);

            var weekDifference = metaTrackersUpdateTasks
                .Select(t => t.Result)
                .OfType<DifferenceList<WeekModel>>()
                .ToList();
            
            UpdateFilters(weekDifference, bundle);
     
            var byGroup = _filters.Where(e => e is { GroupId: not null }).Cast<IClientFilter>().ToArray();
            //Интересно, а у учителей могут поставить пару без группы?
            //Спустя несколько дней: Нет, не могут
            var timetableChangeTracker = trackerFactory.Create<LessonModel>(byGroup);
            _logger.LogInformation("Downloading changes (byGroupTrackers: {})", byGroup.Length);
            Task<DifferenceList<LessonModel>> lessonChanges = timetableChangeTracker.DetectChanges(cancellationToken);

            lessonChanges.Wait(cancellationToken);
            
            var hs = timetableChangeTracker.LastReceive.ToHashSet();
            if (hs.Count != timetableChangeTracker.LastReceive.Count(_ => true))
                _statusReport.Report(BackendStatus.OtherException, "What???");

            Timetable = timetableChangeTracker.LastReceive.ToList().AsReadOnly();
            Groups = bundle.GroupTracker.LastReceive.ToList().AsReadOnly();
            Teachers = bundle.TeacherTracker.LastReceive.ToList().AsReadOnly();
            Rooms = bundle.RoomTracker.LastReceive.ToList().AsReadOnly();
            Weeks = bundle.WeekTracker.LastReceive.ToList().AsReadOnly();

            scope.DisposeAsync();
            
            _logger.LogInformation("{} lessons downloaded in {} milliseconds", hs.Count, (DateTime.Now - start).TotalMilliseconds);
            return Task.FromResult<List<IDifferenceList>>([..metaTrackersUpdateTasks.Select(e => e.Result), lessonChanges.Result]);
        }
    }

    private class ChangeTrackerBundle(IChangeTrackerFactory factory)
    {
        public IChangeTracker<GroupModel> GroupTracker { get; } = factory.Create<GroupModel>(MetaClientFilter.By(DtoType.Group));
        public IChangeTracker<TeacherModel> TeacherTracker { get; } = factory.Create<TeacherModel>(MetaClientFilter.By(DtoType.Teacher));
        public IChangeTracker<RoomModel> RoomTracker { get; } = factory.Create<RoomModel>(MetaClientFilter.By(DtoType.Room));
        public IChangeTracker<WeekModel> WeekTracker { get; } = factory.Create<WeekModel>(MetaClientFilter.By(DtoType.Week));
        public IChangeTracker[] MetaTrackers => [GroupTracker, TeacherTracker, RoomTracker, WeekTracker];
    }
}