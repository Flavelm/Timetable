using System.Collections.ObjectModel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TimetableDto.Hook;
using TimetableDto.Timetable;
using TimetableTelegramBot.Contexts;
using TimetableTelegramBot.Model.Filter;
using TimetableTelegramBot.Model.Timetable;
using TimetableTelegramBot.Telegram;

namespace TimetableTelegramBot.Services;

public class BackendCache : ILessonCache, ITimetableCache
{
    private readonly object _lock = new();
    
    private readonly ILogger<BackendCache> _logger;
    private readonly TelegramUserNotifier? _notifier;
    private readonly ILessonTimeService _timeService;
    private readonly IServiceProvider _serviceProvider;
    private readonly TimetableDownloader _refresher;

    private readonly List<ITimetableDto> _dtos;

    public IEnumerable<GroupDto> Groups => _dtos.OfType<GroupDto>();
    public IEnumerable<TeacherDto> Teachers => _dtos.OfType<TeacherDto>();
    public IEnumerable<RoomDto> Rooms => _dtos.OfType<RoomDto>();
    public IEnumerable<WeekDto> Weeks => _dtos.OfType<WeekDto>();

    public DateOnly EarlyLimitDate { get; private set; }
    public DateOnly LaterLimitDate { get; private set; }
    
    public BackendCache(
        ILogger<BackendCache> logger,
        IServiceProvider serviceProvider,
        ILessonTimeService timeService,
        TelegramUserNotifier? notifier,
        TimetableDownloader refresher)
    {
        _logger = logger;
        _notifier = notifier;
        _timeService = timeService;
        _serviceProvider = serviceProvider;
        _refresher = refresher;
        _dtos = new List<ITimetableDto>();
        EarlyLimitDate = DateOnly.FromDateTime(DateTime.UtcNow);
        LaterLimitDate = DateOnly.FromDateTime(DateTime.UtcNow);
        refresher.Received += RefresherOnReceived;
    }
    
    private void RefresherOnReceived(object? sender, ReadOnlyCollection<ITimetableDto> e)
    {
        Monitor.Enter(_lock);
        List<ITimetableDto> dtos = e.ToList();

        using IServiceScope scope = _serviceProvider.CreateScope();
        using LessonContext ctx = scope.ServiceProvider.GetRequiredService<LessonContext>();
        
        _logger.LogInformation("Received cache update");

        HashSet<LessonModel> newLessons = new HashSet<LessonModel>(dtos.Count);
        
        _dtos.Clear();
        foreach (var dto in dtos)
        {
            switch (dto)
            {
                case GroupDto { Type: DtoType.Group } groupDto:
                    _dtos.Add(groupDto);
                    break;
                case TeacherDto { Type: DtoType.Teacher } teacherDto:
                    _dtos.Add(teacherDto);
                    break;
                case RoomDto { Type: DtoType.Room } roomDto:
                    _dtos.Add(roomDto);
                    break;
                case WeekDto { Type: DtoType.Week } weekDto:
                    _dtos.Add(weekDto);
                    break;
                case TimetableLessonDto { Type: DtoType.Timetable } lessonDto:
                    LessonModel lessonModel = LessonModel.From(lessonDto);
                    if (!newLessons.Add(lessonModel))
                    {
                        _logger.LogError("Duplicate {}", dto.Type);
                        _notifier?.NotifyAdminsAsync(
                            $"Попался дубликат урока с ID:{lessonDto.Id}");
                    }
                    break;
                default:
                    _logger.LogError("Unknown update type {}", dto.Type);
                    _notifier?.NotifyAdminsAsync(
                        $"Неведомая хрень с типом {dto.GetType().Name} называющая себя {dto.Type}");
                    break;
            }
        }

        DateOnly earlyInNew = newLessons.Min(model => model.Date);

        IQueryable<LessonModel> toRemove = ctx.Lessons
            .Where(m => m.Date >= earlyInNew);

        ctx.Lessons.RemoveRange(toRemove);

        ctx.SaveChanges();
        
        ctx.Lessons.AddRange(newLessons);
        
        ctx.SaveChanges();
        Monitor.Exit(_lock);
        Task.WaitAll(FindDates());
    }

    private async Task FindDates()
    {
        using IServiceScope scope = _serviceProvider.CreateScope();
        await using LessonContext ctx = scope.ServiceProvider.GetRequiredService<LessonContext>();
        
        Monitor.Enter(_lock);
        EarlyLimitDate = ctx.Lessons.Min(e => e.Date);
        LaterLimitDate = ctx.Lessons.Max(e => e.Date);

        Monitor.Exit(_lock);
    }
    
    public async Task RefreshCacheIfNeeded()
    {
        CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
        
        await _refresher.DownloadAsync(cancellationTokenSource.Token);
    }
    
    public LessonModel[] GetByFilter(FilterByRole filter, DateOnly dateOnly)
    {
        using IServiceScope scope = _serviceProvider.CreateScope();
        using LessonContext ctx = scope.ServiceProvider.GetRequiredService<LessonContext>();
        
        IQueryable<LessonModel> model = ctx.Lessons;//.Include(e => e.Moodle);
        switch (filter.Role)
        {   
            case LessonRole.Student: model = model.Where(e => e.GroupId == filter.RoleId); break;
            case LessonRole.Teacher: model = model.Where(e => e.TeacherId == filter.RoleId); break;
            case LessonRole.Room: model = model.Where(e => e.RoomId == filter.RoleId); break;
        }
        
        LessonModel[] lessonModels = model
            .Where(e => e.Date == dateOnly)
            .ToArray();
        foreach (var lessonModel in lessonModels)
            if (lessonModel.Time is null)
                lessonModel.UseTime(_timeService); //TODO Снижает производительность?
        return lessonModels;
    }

    public GroupDto? GetGroupByFilter(FilterByRole filter)
    {
        if (filter.Role != LessonRole.Student)
            return null;
        return Groups.FirstOrDefault(e => e.Id == filter.RoleId);
    }
}