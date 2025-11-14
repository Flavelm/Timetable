using Dto.Converters;
using Dto.Timetable;

namespace Lesson.Services;

public interface ILessonService : IRepositoryService<LessonDto>
{
    DateOnly EarlyLimitDate { get; }
    DateOnly LaterLimitDate { get; }

    Task<IEnumerable<LessonDto>> AddLessons(IEnumerable<LessonDto> lessons);
    Task<IEnumerable<LessonDto>> TryGetByWeeksCount(int count);

    Task<IEnumerable<LessonDto>> GetBy(DtoType type, int dtoId, DateOnly? dateOnly, TimeSpan? offset);
    Task<IEnumerable<LessonDto>> GetBy(DtoType type, int dtoId, DayOfWeek dayOfWeek, TimeSpan? offset);
    Task<IEnumerable<LessonDto>> GetBy(DtoType type, int dtoId, DateOnly startDate, DateOnly endDate);
    Task<IEnumerable<LessonDto>> GetBy(DateOnly startDate, DateOnly endDate);
}

