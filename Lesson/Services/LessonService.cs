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
    : RepositoryService<LessonModel, LessonDto>(logger, context, dtoToModel, modelToDto), ILessonService
{
    private readonly TimeSpan _serverOffset = configuration?.GetValue<TimeSpan?>("ServerTimeOffset") ?? TimeSpan.Zero;
    
    public DateOnly EarlyLimitDate { get; private set; } = DateOnly.MinValue;
    public DateOnly LaterLimitDate  { get; private set; } = DateOnly.MinValue;

    public async Task<IEnumerable<LessonDto>> AddLessons(IEnumerable<LessonDto> lessons)
    {
        var lessonModels = lessons.Select(dtoToModel.Convert).ToList();

        await context.Lessons.AddRangeAsync(lessonModels);
        await context.SaveChangesAsync();

        if (lessonModels.Count > 0)
        {
            var min = context.Lessons.Min(e => e.Date);
            var max = context.Lessons.Max(l => l.Date);
            if (EarlyLimitDate == DateOnly.MinValue || min < EarlyLimitDate) EarlyLimitDate = min;
            if (LaterLimitDate  == DateOnly.MinValue || max > LaterLimitDate)  LaterLimitDate  = max;
        }

        logger.LogInformation("Added {Count} lessons", lessonModels.Count);
        return lessonModels.Select(modelToDto.Convert);
    }

    public async Task<IEnumerable<LessonDto>> TryGetByWeeksCount(int count)
    {
        if (count <= 0) return [];

        var start = ComputeNeededDate(dateOnly: null, dayOfWeek: null, offset: TimeSpan.Zero);
        var end   = start.AddDays(count * 7 - 1);

        var models = await context.Lessons
            .AsNoTracking()
            .Where(l => l.Date >= start && l.Date <= end)
            .ToListAsync();

        return models.Select(modelToDto.Convert);
    }

    public async Task<IEnumerable<LessonDto>> GetBy(DtoType type, int dtoId, DateOnly? dateOnly, TimeSpan? offset)
    {
        var neededDate = ComputeNeededDate(dateOnly, null, offset ?? TimeSpan.Zero);

        var models = await ApplyFilterByType(context.Lessons.AsNoTracking(), type, dtoId)
            .Where(l => l.Date == neededDate)
            .ToListAsync();

        return models.Select(modelToDto.Convert);
    }

    public async Task<IEnumerable<LessonDto>> GetBy(DtoType type, int dtoId, DayOfWeek dayOfWeek, TimeSpan? offset)
    {
        var neededDate = ComputeNeededDate(null, dayOfWeek, offset ?? TimeSpan.Zero);

        var models = await ApplyFilterByType(context.Lessons.AsNoTracking(), type, dtoId)
            .Where(l => l.Date == neededDate)
            .ToListAsync();

        return models.Select(modelToDto.Convert);
    }

    public async Task<IEnumerable<LessonDto>> GetBy(DtoType type, int dtoId, DateOnly startDate, DateOnly endDate)
    {
        var models = await ApplyFilterByType(context.Lessons.AsNoTracking(), type, dtoId)
            .Where(l => l.Date >= startDate && l.Date <= endDate)
            .ToListAsync();

        return models.Select(modelToDto.Convert);
    }

    public async Task<IEnumerable<LessonDto>> GetBy(DateOnly startDate, DateOnly endDate)
    {
        var models = await context.Lessons
            .AsNoTracking()
            .Where(l => l.Date >= startDate && l.Date <= endDate)
            .ToListAsync();

        return models.Select(modelToDto.Convert);
    }

    public async Task<IEnumerable<LessonDto>> GetAll()
    {
        var models = await context.Lessons.AsNoTracking().ToListAsync();
        return models.Select(modelToDto.Convert);
    }

    public async Task DeleteLessonsBy(IEnumerable<Guid> ids)
    {
        var set = ids.ToHashSet();
        var toDelete = await context.Lessons
            .Where(l => l.Id.HasValue && set.Contains(l.Id.Value))
            .ToListAsync();

        if (toDelete.Count == 0) return;

        context.Lessons.RemoveRange(toDelete);
        await context.SaveChangesAsync();

        logger.LogInformation("Deleted {Count} lessons", toDelete.Count);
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