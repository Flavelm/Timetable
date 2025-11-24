using Dto.Timetable;

namespace Lesson.Services;

public interface ILessonService : IRepository<LessonDto>
{
    DateOnly EarlyLimitDate { get; }
    DateOnly LaterLimitDate { get; }

    Task<IEnumerable<LessonDto>> GetBy(LessonQueryDto? queryDto);
    Task DeleteLessonsBy(IEnumerable<Guid> ids);
}
