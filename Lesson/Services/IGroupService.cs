using Dto.Timetable;

namespace Lesson.Services;

public interface IGroupService : IEntityService<GroupDto>
{
    Task<IEnumerable<GroupDto>> GetByIdsAsync(IEnumerable<Guid> ids);
    Task<IEnumerable<GroupDto>> GetAllAsync();
    Task<List<GroupDto>> CreateAsync(List<GroupDto> dtos);
    Task<bool> DeleteAsync(IEnumerable<Guid> ids);
}
