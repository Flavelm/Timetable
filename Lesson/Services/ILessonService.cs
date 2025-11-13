using Dto.Converters;
using Dto.Timetable;
using Lesson.Model.Lesson;

namespace Lesson.Services;

public interface ILessonService : IEntityService<LessonDto>
{
    public DateOnly EarlyLimitDate { get; }
    public DateOnly LaterLimitDate { get; }

    Task<IEnumerable<LessonDto>> AddLessons(IEnumerable<LessonDto> lessons);
    Task<IEnumerable<LessonDto>> TryGetByWeeksCount(int count);
    Task<IEnumerable<LessonDto>> GetBy(DtoType type, int dtoId, DateOnly? dateOnly, TimeSpan? offset);
    Task<IEnumerable<LessonDto>> GetBy(DtoType type, int dtoId, DayOfWeek dayOfWeek, TimeSpan? offset);
    Task<IEnumerable<LessonDto>> GetBy(DtoType type, int dtoId, DateOnly startDate, DateOnly endDate);
    Task<IEnumerable<LessonDto>> GetBy(DateOnly startDate, DateOnly endDate);
    Task<IEnumerable<LessonDto>> GetAll();
    Task DeleteLessonsBy(IEnumerable<Guid> ids);
}
