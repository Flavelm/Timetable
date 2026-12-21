using System.Collections.ObjectModel;
using Dto.Backend;
using TimetableHookApi.Client.Filter;
using TimetableHookApi.Models;
using TimetableHookApi.Models.Abstracts;
using TimetableHookApi.Models.ChangeTracker;
using TimetableHookApi.Models.Timetable;
using TimetableHookApi.Services.ChangeTracker;
using DtoType = Dto.Converters.DtoType;

namespace TimetableHookApi.Services;

public class ChangeCollector : IChangeCollector
{
    //private const string FiltersKey = "Filters";
    
    private readonly ILogger<ChangeCollector> _logger;
    private readonly IConfiguration _configuration;

    private readonly IServiceScopeFactory _scopeFactory;
    
    private readonly HashSet<TimetableClientFilter> _filters;
    
    private readonly StatusReport _statusReport;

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

    private void UpdateFilters(List<IDifferenceList> updates, ChangeTrackerBundle bundle, IFilterPersistent filterPersistent)
    {
        _logger.LogDebug("Filters update requested");

        Dictionary<Type, IDifferenceList> differenceLists = new();

        void Apply(IDifferenceList list)
        {
            var ofList = list.GetType();
            if (differenceLists.TryGetValue(ofList, out var e) && !ReferenceEquals(e, list))
                e.Apply(list);
            differenceLists[ofList] = list;
        }
        
        DifferenceList<T> GetDifferenceList<T>() where T : IEquatable<T>, IDtoTransformable
        {
            var diff = differenceLists
                .Select(e => e.Value)
                .OfType<DifferenceList<T>>()
                .FirstOrDefault();
            if (diff == null)
                differenceLists.Add(typeof(DifferenceList<T>), diff = new());
            return diff;
        } 
        
        foreach (var update in updates)
            Apply(update);
        
        _logger.LogInformation("New total weeks received: {count}", GetDifferenceList<WeekModel>().Added.Count);

        int? weeksCheckCount = _configuration.GetValue<int?>("WeeksCheckCount");
        var weeks = bundle.WeekTracker.LastReceive.ToList();
        weeks.Sort((e0, e1) => e1.StartWeek.DayNumber - e0.StartWeek.DayNumber);
        weeksCheckCount ??= 2;
        List<WeekModel> latestWeeks = weeks.Count > weeksCheckCount ? weeks.Slice(0, weeksCheckCount.Value) : weeks;
        
        List<TimetableClientFilter> newFilters = new();
        
        //Небольшая заметка: В конечном листе используется HashSet
        
        foreach (var weekDto in latestWeeks)
        {
            foreach (var groupDto in bundle.GroupTracker.LastReceive.ToList())
                newFilters.Add(TimetableClientFilter.ByGroup(groupDto, weekDto));
            foreach (var roomDto in bundle.RoomTracker.LastReceive.ToList())
                newFilters.Add(TimetableClientFilter.ByRoom(roomDto, weekDto));
            foreach (var teacherDto in bundle.TeacherTracker.LastReceive.ToList())
                newFilters.Add(TimetableClientFilter.ByTeacher(teacherDto, weekDto));
        }
        
        
        DateRangeModel trackingDateRange = new DateRangeModel(latestWeeks.Last().StartWeek, latestWeeks.First().EndWeek);
        HashSet<TimetableClientFilter> forRemove = new();

        HashSet<int> removedGroups = GetDifferenceList<GroupModel>().Removed.Select(e => e.DtoId).ToHashSet();
        HashSet<int> removedTeachers =  GetDifferenceList<TeacherModel>().Removed.Select(e => e.DtoId).ToHashSet();
        HashSet<int> removedRooms =  GetDifferenceList<RoomModel>().Removed.Select(e => e.DtoId).ToHashSet();
        
        lock (_filters)
        {
            foreach (var filter in _filters)
            {
                var week = filter.Week;
                if (!trackingDateRange.IsInRange(week.StartWeek))
                    forRemove.Add(filter);
                if (GetDifferenceList<WeekModel>().Removed.Contains(week))
                    forRemove.Add(filter);
                if (filter.GroupId is { } gi && removedGroups.Contains(gi))
                    forRemove.Add(filter);
                if (filter.TeacherId is { } ti && removedTeachers.Contains(ti))
                    forRemove.Add(filter);
                if (filter.RoomId is { } ri && removedRooms.Contains(ri))
                    forRemove.Add(filter);
            }
            
            _filters.RemoveWhere(forRemove.Contains);
            foreach (var receiverFilter in newFilters) _filters.Add(receiverFilter);
        }
        
        filterPersistent.Activate(forRemove, false);
        
        _logger.LogInformation("Filters updated. New: {}, Removed: {}, Total: {}", newFilters.Count, forRemove.Count, _filters.Count);
    }

    public async Task<List<IDifferenceList>> CollectChanges(TimetableClientFilter clientFilter, CancellationToken cancellationToken)
    {
        _logger.LogTrace("Requested update by filter");
        lock (_filters)
            if (!_filters.Contains(clientFilter))
                throw new ArgumentException("Filter not exists!!!");
        
        _logger.LogInformation("Requested update by filter {}", clientFilter.CacheKey);
        
        AsyncServiceScope scope = _scopeFactory.CreateAsyncScope();
        var provider = scope.ServiceProvider;
        var trackerFactory = provider.GetRequiredService<IChangeTrackerFactory>();

        var filterPersistent = provider.GetRequiredService<IFilterPersistent>();
        
        if (_filters.Count <= 0)
            foreach (var filter in filterPersistent.GetActiveFilters().OfType<TimetableClientFilter>())
                _filters.Add(filter);
        
        IChangeTracker<LessonModel> tracker = await trackerFactory.CreateAsync<LessonModel>(clientFilter);

        var result = await tracker.DetectUntypedChanges(cancellationToken);
        
        var log = provider.GetRequiredService<ILog>();
        await log.Increment(result);
        
        await scope.DisposeAsync();
        return [result];
    }

    public Task<List<IDifferenceList>> CollectAllChanges(CancellationToken cancellationToken)
    {
        DateTime start = DateTime.Now;
        
        lock (_filters)
        {
            AsyncServiceScope scope = _scopeFactory.CreateAsyncScope();
            var provider = scope.ServiceProvider;
            var trackerFactory = provider.GetRequiredService<IChangeTrackerFactory>();

            var filterPersistent = provider.GetRequiredService<IFilterPersistent>();

            if (_filters.Count <= 0)
                foreach (var filter in filterPersistent.GetActiveFilters().OfType<TimetableClientFilter>())
                    _filters.Add(filter);
            
            //LoadFilters(provider.GetRequiredService<IDistributedCache>());
            
            var bundle = new ChangeTrackerBundle(trackerFactory);

            Task<IDifferenceList>[] metaTrackersUpdateTasks = bundle.MetaTrackers
                .Select(e => e.DetectUntypedChanges(cancellationToken))
                .ToArray();
            _logger.LogInformation("Downloading meta changes {}", metaTrackersUpdateTasks.Length);

            Task.WaitAll(metaTrackersUpdateTasks.ToArray<Task>(), cancellationToken);

            var weekDifference = metaTrackersUpdateTasks
                .Select(t => t.Result)
                .ToList();
            
            UpdateFilters(weekDifference, bundle, filterPersistent);
     
            var byGroup = _filters
                .Where(e => e is { GroupId: not null })
                .Cast<IClientFilter>()
                .ToArray();
            //Интересно, а у учителей могут поставить пару без группы?
            //Спустя несколько дней: Нет, не могут
            var timetableChangeTracker = trackerFactory.CreateAsync<LessonModel>(byGroup).ConfigureAwait(true).GetAwaiter().GetResult();
            _logger.LogInformation("Downloading changes (byGroupTrackers: {})", byGroup.Length);
            Task<DifferenceList<LessonModel>> lessonChanges = timetableChangeTracker.DetectChanges(cancellationToken);

            lessonChanges.Wait(cancellationToken);
            
            var hs = timetableChangeTracker.LastReceive.ToHashSet();
            if (hs.Count != timetableChangeTracker.LastReceive.Count(_ => true))
                _statusReport.Report(BackendStatus.OtherException, "What???");

            List<IDifferenceList> differenceLists =
                [..metaTrackersUpdateTasks.Select(e => e.Result), lessonChanges.Result];
            
            List<Task> increment = new();
            var log = provider.GetRequiredService<ILog>();
            foreach (var diff in differenceLists)
                increment.Add(log.Increment(diff));
            
            Timetable = timetableChangeTracker.LastReceive.ToList().AsReadOnly();
            Groups = bundle.GroupTracker.LastReceive.ToList().AsReadOnly();
            Teachers = bundle.TeacherTracker.LastReceive.ToList().AsReadOnly();
            Rooms = bundle.RoomTracker.LastReceive.ToList().AsReadOnly();
            Weeks = bundle.WeekTracker.LastReceive.ToList().AsReadOnly();

            
            //SaveFilters(provider.GetRequiredService<IDistributedCache>());

            Task.WaitAll(increment.ToArray(), cancellationToken);
            
            scope.DisposeAsync();
            
            _logger.LogInformation("{} lessons downloaded in {} milliseconds", hs.Count, (DateTime.Now - start).TotalMilliseconds);
            return Task.FromResult(differenceLists);
        }
    }

    /*private void SaveFilters(IDistributedCache cache)
    {
        HashSet<string> filters;
        lock (_filters) 
            filters = _filters.Select(e => e.ToString()).ToHashSet();
        
        string json = JsonSerializer.Serialize(filters);
        
        cache.SetAsync(FiltersKey, Encoding.ASCII.GetBytes(json)).Wait();
    }
    
    private void LoadFilters(IDistributedCache cache)
    {
        var getString = cache.GetAsync(FiltersKey);
        getString.Wait();
        byte[]? bJson = getString.Result;
        if (bJson == null)
            return;

        string json = Encoding.ASCII.GetString(bJson);
        List<string>? filters = JsonSerializer.Deserialize<List<string>>(json);
        if (filters == null)
            return;
        
        lock (_filters)
            foreach (var filter in filters.Select(TimetableClientFilter.FromString))
                _filters.Add(filter);
    }*/

    private class ChangeTrackerBundle(IChangeTrackerFactory factory)
    {
        public IChangeTracker<GroupModel> GroupTracker { get; } = factory.CreateAsync<GroupModel>(MetaClientFilter.By(DtoType.Group)).ConfigureAwait(true).GetAwaiter().GetResult();
        public IChangeTracker<TeacherModel> TeacherTracker { get; } = factory.CreateAsync<TeacherModel>(MetaClientFilter.By(DtoType.Teacher)).ConfigureAwait(true).GetAwaiter().GetResult();
        public IChangeTracker<RoomModel> RoomTracker { get; } = factory.CreateAsync<RoomModel>(MetaClientFilter.By(DtoType.Room)).ConfigureAwait(true).GetAwaiter().GetResult();
        public IChangeTracker<WeekModel> WeekTracker { get; } = factory.CreateAsync<WeekModel>(MetaClientFilter.By(DtoType.Week)).ConfigureAwait(true).GetAwaiter().GetResult();
        public IChangeTracker[] MetaTrackers => [GroupTracker, TeacherTracker, RoomTracker, WeekTracker];
    }
}
