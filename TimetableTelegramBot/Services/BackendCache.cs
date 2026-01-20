using System.Collections.ObjectModel;
using Microsoft.Extensions.Logging;
using Dto.Converters;
using Dto.Timetable;
using TimetableTelegramBot.Model.Filter;
using TimetableTelegramBot.Model.Timetable;
using TimetableTelegramBot.Telegram;

namespace TimetableTelegramBot.Services;

public class BackendCache : ILessonCache, ITimetableCache
{
    private readonly object _lock = new();
    
    private readonly ILogger<BackendCache> _logger;
    private readonly TelegramUserNotifier? _notifier;
    private readonly TimetableDownloader _refresher;

    private readonly List<ITimetableDto> _dtos;
    private readonly List<LessonModel> _lessons;

    public IEnumerable<GroupDto> Groups
    {
        get { lock (_lock) return _dtos.OfType<GroupDto>().ToList(); }
    }
    public IEnumerable<TeacherDto> Teachers
    {
        get { lock (_lock) return _dtos.OfType<TeacherDto>().ToList(); }
    }
    public IEnumerable<RoomDto> Rooms
    {
        get { lock (_lock) return _dtos.OfType<RoomDto>().ToList(); }
    }
    public IEnumerable<WeekDto> Weeks
    {
        get { lock (_lock) return _dtos.OfType<WeekDto>().ToList(); }
    }

    public DateOnly EarlyLimitDate { get; private set; }
    public DateOnly LaterLimitDate { get; private set; }
    
    public BackendCache(
        ILogger<BackendCache> logger,
        TelegramUserNotifier? notifier,
        TimetableDownloader refresher)
    {
        _logger = logger;
        _notifier = notifier;
        _refresher = refresher;
        _dtos = new List<ITimetableDto>();
        _lessons = new List<LessonModel>();
        EarlyLimitDate = DateOnly.FromDateTime(DateTime.UtcNow);
        LaterLimitDate = DateOnly.FromDateTime(DateTime.UtcNow);
        refresher.Received += RefresherOnReceived;
    }
    
    private void RefresherOnReceived(object? sender, ReadOnlyCollection<IDto> e)
    {
        lock (_lock)
        {
            List<IDto> dtos = e.ToList();

            _logger.LogInformation("Received cache update");

            HashSet<LessonModel> newLessons = new(dtos.Count);
            
            _dtos.Clear();
            _lessons.Clear();
            foreach (var dto in dtos)
            {
                switch (dto)
                {
                    case Dto.Source.GroupDto { Type: DtoType.SourceGroup } groupDto:
                        _dtos.Add(SourceMappers.Group.Convert(groupDto));
                        break;
                    case Dto.Source.TeacherDto { Type: DtoType.SourceTeacher } teacherDto:
                        _dtos.Add(SourceMappers.Teacher.Convert(teacherDto));
                        break;
                    case Dto.Source.RoomDto { Type: DtoType.SourceRoom } roomDto:
                        _dtos.Add(SourceMappers.Room.Convert(roomDto));
                        break;
                    case Dto.Source.WeekDto { Type: DtoType.SourceWeek } weekDto:
                        _dtos.Add(SourceMappers.Week.Convert(weekDto));
                        break;
                    case Dto.Source.LessonDto { Type: DtoType.SourceLesson } lessonDto:
                        LessonModel lessonModel = LessonModel.From(SourceMappers.Lesson.Convert(lessonDto));
                        if (!newLessons.Add(lessonModel))
                        {
                            _logger.LogError("Duplicate {}", dto.Type);
                            _notifier?.NotifyAdminsAsync(
                                $"Попался дубликат урока с ID:{lessonDto.Id}");
                            continue;
                        }
                        _lessons.Add(lessonModel);
                        break;
                    default:
                        _logger.LogError("Unknown update type {}", dto.Type);
                        _notifier?.NotifyAdminsAsync(
                            $"Неведомая хрень с типом {dto.GetType().Name} называющая себя {dto.Type}");
                        break;
                }
            }

            if (_lessons.Count > 0)
            {
                EarlyLimitDate = _lessons.Min(model => model.Date);
                LaterLimitDate = _lessons.Max(model => model.Date);
            }
            else
            {
                EarlyLimitDate = DateOnly.FromDateTime(DateTime.UtcNow);
                LaterLimitDate = EarlyLimitDate;
            }
        }
    }

    public async Task RefreshCacheIfNeeded()
    {
        CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
        
        await _refresher.DownloadAsync(cancellationTokenSource.Token);
    }
    
    public async Task<List<LessonModel>> GetByFilter(FilterByRole filter, DateOnly dateOnly)
    {
        List<LessonModel> lessonModels;
        lock (_lock)
        {
            IEnumerable<LessonModel> source = _lessons;
            switch (filter.Role)
            {   
                case LessonRole.Student: source = source.Where(e => e.GroupId == filter.RoleId); break;
                case LessonRole.Teacher: source = source.Where(e => e.TeacherId == filter.RoleId); break;
                case LessonRole.Room: source = source.Where(e => e.RoomId == filter.RoleId); break;
            }
            lessonModels = source
                .Where(e => e.Date == dateOnly)
                .ToList();
        }
        return await Task.FromResult(lessonModels);
    }

    public GroupDto? GetGroupByFilter(FilterByRole filter)
    {
        if (filter.Role != LessonRole.Student)
            return null;
        lock (_lock)
        {
            return _dtos.OfType<GroupDto>().FirstOrDefault(e => e.Id == filter.RoleId);
        }
    }
}
