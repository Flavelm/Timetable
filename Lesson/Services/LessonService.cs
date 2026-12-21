using System.Globalization;
using Dto.Converters;
using Dto.Delta;
using Dto.Timetable;
using Lesson.Contexts;
using Lesson.Mapper;
using Lesson.Model.Lesson;
using Microsoft.EntityFrameworkCore;

namespace Lesson.Services;

public class LessonService 
    : Repository<LessonModel, LessonDto>, ILessonService //Ну а почему бы и нет? Кто такой СОЛИД???
{
    private readonly TimeSpan _serverOffset;
    private readonly ILogger<LessonService> _logger;
    private readonly LessonContext _context;
    private readonly IMapper<LessonModel, LessonDto> _modelToDto;

    public LessonService(
        ILogger<LessonService> logger,
        LessonContext context,
        IMapper<LessonDto, LessonModel> dtoToModel,
        IMapper<LessonModel, LessonDto> modelToDto,
        IConfiguration? configuration = null) 
        : base(logger, context, dtoToModel, modelToDto)
    {
        _logger = logger;
        _context = context;
        _modelToDto = modelToDto;
        _serverOffset = configuration?.GetValue<TimeSpan?>("ServerTimeOffset") ?? TimeSpan.Zero;

        var defaultDate = DateOnly.FromDateTime(DateTimeOffset.UtcNow.Add(_serverOffset).DateTime);
        try
        {
            EarlyLimitDate = Set.Min(e => e.Date);
            LaterLimitDate = Set.Max(e => e.Date);
        }
        catch (InvalidOperationException)
        {
            EarlyLimitDate = defaultDate;
            LaterLimitDate = defaultDate;
        }
    }

    public DateOnly EarlyLimitDate { get; private set; }
    public DateOnly LaterLimitDate  { get; private set; }

    public async Task<IEnumerable<LessonDto>> GetBy(LessonQueryDto? queryDto)
    {
        if (queryDto == null)
            return await GetAll();

        if (queryDto.WeeksCount.HasValue)
        {
            var weeksCount = queryDto.WeeksCount.Value;
            if (weeksCount <= 0)
                throw new ArgumentException("'weeksCount' must be greater than zero.");

            return await TryGetByWeeksCount(weeksCount);
        }

        var filter = queryDto.FilterDto;
        if (filter == null)
            return await GetAll();

        var filterTarget = ResolveSearchTarget(filter);
        (DateOnly Start, DateOnly End)? weekRange = filter.Week != null ? ParseWeek(filter.Week) : null;

        if (weekRange.HasValue)
        {
            var (start, end) = weekRange.Value;
            if (filterTarget.HasValue)
                return await GetBy(filterTarget.Value.type, filterTarget.Value.dtoId, start, end);

            return await GetBy(start, end);
        }

        if (!filterTarget.HasValue)
            return await GetAll();

        var (type, dtoId) = filterTarget.Value;

        if (queryDto.DayOfWeek.HasValue)
            return await GetBy(type, dtoId, queryDto.DayOfWeek.Value, queryDto.Offset);

        return await GetBy(type, dtoId, (DateOnly?)null, queryDto.Offset);
    }

    protected override async Task Add(List<LessonModel> models)
    {
        await base.Add(models);
        if (models.Count > 0)
        {
            var min = models.Min(e => e.Date);
            var max = models.Max(l => l.Date);
            if (min < EarlyLimitDate) EarlyLimitDate = min;
            if (max > LaterLimitDate) LaterLimitDate  = max;
        }
    }
    
    public async Task<IEnumerable<LessonDto>> TryGetByWeeksCount(int count)
    {
        if (count <= 0) return [];

        var start = ComputeNeededDate(dateOnly: null, dayOfWeek: null, offset: TimeSpan.Zero);
        var end   = start.AddDays(count * 7 - 1);

        var models = await _context.Lessons
            .AsNoTracking()
            .Where(l => l.Date >= start && l.Date <= end)
            .ToListAsync();

        return models.Select(_modelToDto.Convert);
    }

    public async Task<IEnumerable<LessonDto>> GetBy(DtoType type, int dtoId, DateOnly? dateOnly, TimeSpan? offset)
    {
        var neededDate = ComputeNeededDate(dateOnly, null, offset ?? TimeSpan.Zero);

        var models = await ApplyFilterByType(_context.Lessons.AsNoTracking(), type, dtoId)
            .Where(l => l.Date == neededDate)
            .ToListAsync();

        return models.Select(_modelToDto.Convert);
    }

    public async Task<IEnumerable<LessonDto>> GetBy(DtoType type, int dtoId, DayOfWeek dayOfWeek, TimeSpan? offset)
    {
        var neededDate = ComputeNeededDate(null, dayOfWeek, offset ?? TimeSpan.Zero);

        var models = await ApplyFilterByType(_context.Lessons.AsNoTracking(), type, dtoId)
            .Where(l => l.Date == neededDate)
            .ToListAsync();

        return models.Select(_modelToDto.Convert);
    }

    public async Task<IEnumerable<LessonDto>> GetBy(DtoType type, int dtoId, DateOnly startDate, DateOnly endDate)
    {
        var models = await ApplyFilterByType(_context.Lessons.AsNoTracking(), type, dtoId)
            .Where(l => l.Date >= startDate && l.Date <= endDate)
            .ToListAsync();

        return models.Select(_modelToDto.Convert);
    }

    public async Task<IEnumerable<LessonDto>> GetBy(DateOnly startDate, DateOnly endDate)
    {
        var models = await _context.Lessons
            .AsNoTracking()
            .Where(l => l.Date >= startDate && l.Date <= endDate)
            .ToListAsync();

        return models.Select(_modelToDto.Convert);
    }

    public async Task<IEnumerable<LessonDto>> GetAll()
    {
        var models = await _context.Lessons.AsNoTracking().ToListAsync();
        return models.Select(_modelToDto.Convert);
    }

    public async Task DeleteLessonsBy(IEnumerable<Guid> ids)
    {
        var set = ids.ToHashSet();
        var toDelete = await _context.Lessons
            .Where(l => l.Id.HasValue && set.Contains(l.Id.Value))
            .ToListAsync();

        if (toDelete.Count == 0) return;

        _context.Lessons.RemoveRange(toDelete);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted {Count} lessons", toDelete.Count);
    }

    private static (DtoType type, int dtoId)? ResolveSearchTarget(TimetableFilterDto filter)
    {
        var candidates = new List<(DtoType type, int dtoId)>();

        if (filter.GroupId.HasValue)
            candidates.Add((DtoType.Group, filter.GroupId.Value));
        if (filter.TeacherId.HasValue)
            candidates.Add((DtoType.Teacher, filter.TeacherId.Value));
        if (filter.RoomId.HasValue)
            candidates.Add((DtoType.Room, filter.RoomId.Value));

        return candidates.Count switch
        {
            0 => null,
            1 => candidates[0],
            _ => throw new ArgumentException("Only one of group_id, teacher_id or room_id can be specified.")
        };
    }

    private static (DateOnly Start, DateOnly End) ParseWeek(WeekDto week)
    {
        if (week == null)
            throw new ArgumentNullException(nameof(week));

        if (!DateOnly.TryParse(week.StartWeek, CultureInfo.InvariantCulture, DateTimeStyles.None, out var start))
            throw new ArgumentException("Invalid start_week value in filter.");

        if (!DateOnly.TryParse(week.EndWeek, CultureInfo.InvariantCulture, DateTimeStyles.None, out var end))
            throw new ArgumentException("Invalid end_week value in filter.");

        if (start > end)
            throw new ArgumentException("'start_week' cannot be later than 'end_week'.");

        return (start, end);
    }

    private static IQueryable<LessonModel> ApplyFilterByType(
        IQueryable<LessonModel> query, DtoType type, int dtoId) =>
        type switch
        {
            DtoType.Group   => query.Where(l => l.GroupId   == dtoId),
            DtoType.Teacher => query.Where(l => l.TeacherId == dtoId),
            DtoType.Room    => query.Where(l => l.RoomId    == dtoId),
            _               => query
        };

    private DateOnly ComputeNeededDate(DateOnly? dateOnly, DayOfWeek? dayOfWeek, TimeSpan offset)
    {
        DateOnly neededDateWithoutOffset = dateOnly
                                           ?? DateOnly.FromDateTime(DateTimeOffset.UtcNow.Add(_serverOffset).DateTime);

        if (dayOfWeek.HasValue)
            neededDateWithoutOffset = GetFutureDateForDayOfWeek(dayOfWeek.Value);

        DateTimeOffset neededDateTimeOffsetWithoutOffset =
            neededDateWithoutOffset.ToDateTime(
                TimeOnly.FromDateTime(DateTimeOffset.UtcNow.Add(_serverOffset).DateTime));

        DateTimeOffset neededDateTimeOffset = neededDateTimeOffsetWithoutOffset.Add(offset);

        return DateOnly.FromDateTime(neededDateTimeOffset.DateTime);
    }

    private static DateOnly GetFutureDateForDayOfWeek(DayOfWeek desiredDay)
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        int daysToAdd = ((int)desiredDay - (int)today.DayOfWeek + 7) % 7;
        return today.AddDays(daysToAdd == 0 ? 0 : daysToAdd);
    }
}
