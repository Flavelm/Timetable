using Dto.Timetable;

namespace Lesson.Services;

public interface ITeacherService : IEntityService<TeacherDto>
{
    Task<IEnumerable<TeacherDto>> CreateAsync(IEnumerable<TeacherDto> dtos);
    Task<IEnumerable<TeacherDto>> GetAsync(IEnumerable<Guid>? ids);
    Task<bool> DeleteAsync(IEnumerable<Guid> ids);
}