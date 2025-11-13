using Dto.Timetable;

namespace Lesson.Services;

public interface IWeekService : IEntityService<WeekDto>
{
    Task<WeekDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<WeekDto>> GetAllAsync();
    Task<WeekDto> CreateAsync(WeekDto dto);
    Task<bool> DeleteAsync(Guid id);
}
