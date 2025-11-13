using Dto.Converters;
using Dto.Timetable;
using Lesson.Contexts;
using Lesson.Mapper;
using Lesson.Model.Lesson;
using Microsoft.EntityFrameworkCore;

namespace Lesson.Services;

public class LessonService(
    ILogger<LessonService> logger,
    LessonContext context,
    IMapper<LessonDto, LessonModel> dtoToModel,
    IMapper<LessonModel, LessonDto> modelToDto,
    IConfiguration? configuration = null)
    : EntityServiceBase<LessonModel, LessonDto>, ILessonService
{
    private readonly TimeSpan _serverOffset = configuration?.GetValue<TimeSpan?>("ServerTimeOffset") ?? TimeSpan.Zero;

    protected override ILogger Logger { get; } = logger;
    protected override LessonContext Context { get; } = context;
    protected override IMapper<LessonDto, LessonModel> ModelMapper { get; } = dtoToModel;
    protected override IMapper<LessonModel, LessonDto> DtoMapper { get; } = modelToDto;
    
    public DateOnly EarlyLimitDate { get; private set; } = DateOnly.MinValue;
    public DateOnly LaterLimitDate  { get; private set; } = DateOnly.MinValue;

    public async Task<IEnumerable<LessonDto>> AddLessons(IEnumerable<LessonDto> lessons)
    {
        var lessonModels = lessons.Select(ModelMapper.Convert).ToList();

        await Context.Lessons.AddRangeAsync(lessonModels);
        await Context.SaveChangesAsync();

        if (lessonModels.Count > 0)
        {
            var min = Context.Lessons.Min(e => e.Date);
            var max = Context.Lessons.Max(l => l.Date);
            if (EarlyLimitDate == DateOnly.MinValue || min < EarlyLimitDate) EarlyLimitDate = min;
            if (LaterLimitDate  == DateOnly.MinValue || max > LaterLimitDate)  LaterLimitDate  = max;
        }

        Logger.LogInformation("Added {Count} lessons", lessonModels.Count);
        return lessonModels.Select(DtoMapper.Convert);
    }

    public async Task<IEnumerable<LessonDto>> TryGetByWeeksCount(int count)
    {
        if (count <= 0) return [];

        var start = ComputeNeededDate(dateOnly: null, dayOfWeek: null, offset: TimeSpan.Zero);
        var end   = start.AddDays(count * 7 - 1);

        var models = await Context.Lessons
            .AsNoTracking()
            .Where(l => l.Date >= start && l.Date <= end)
            .ToListAsync();

        return models.Select(DtoMapper.Convert);
    }

    public async Task<IEnumerable<LessonDto>> GetBy(DtoType type, int dtoId, DateOnly? dateOnly, TimeSpan? offset)
    {
        var neededDate = ComputeNeededDate(dateOnly, null, offset ?? TimeSpan.Zero);

        var models = await ApplyFilterByType(Context.Lessons.AsNoTracking(), type, dtoId)
            .Where(l => l.Date == neededDate)
            .ToListAsync();

        return models.Select(DtoMapper.Convert);
    }

    public async Task<IEnumerable<LessonDto>> GetBy(DtoType type, int dtoId, DayOfWeek dayOfWeek, TimeSpan? offset)
    {
        var neededDate = ComputeNeededDate(null, dayOfWeek, offset ?? TimeSpan.Zero);

        var models = await ApplyFilterByType(Context.Lessons.AsNoTracking(), type, dtoId)
            .Where(l => l.Date == neededDate)
            .ToListAsync();

        return models.Select(DtoMapper.Convert);
    }

    public async Task<IEnumerable<LessonDto>> GetBy(DtoType type, int dtoId, DateOnly startDate, DateOnly endDate)
    {
        var models = await ApplyFilterByType(Context.Lessons.AsNoTracking(), type, dtoId)
            .Where(l => l.Date >= startDate && l.Date <= endDate)
            .ToListAsync();

        return models.Select(DtoMapper.Convert);
    }

    public async Task<IEnumerable<LessonDto>> GetBy(DateOnly startDate, DateOnly endDate)
    {
        var models = await Context.Lessons
            .AsNoTracking()
            .Where(l => l.Date >= startDate && l.Date <= endDate)
            .ToListAsync();

        return models.Select(DtoMapper.Convert);
    }

    public async Task<IEnumerable<LessonDto>> GetAll()
    {
        var models = await Context.Lessons.AsNoTracking().ToListAsync();
        return models.Select(DtoMapper.Convert);
    }

    public async Task DeleteLessonsBy(IEnumerable<Guid> ids)
    {
        var set = ids.ToHashSet();
        var toDelete = await Context.Lessons
            .Where(l => l.Id.HasValue && set.Contains(l.Id.Value))
            .ToListAsync();

        if (toDelete.Count == 0) return;

        Context.Lessons.RemoveRange(toDelete);
        await Context.SaveChangesAsync();

        Logger.LogInformation("Deleted {Count} lessons", toDelete.Count);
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