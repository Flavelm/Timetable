using Dto.Timetable;

namespace Lesson.Services;


public interface IRoomService : IEntityService<RoomDto>
{
    Task<IEnumerable<RoomDto>> GetAllAsync();
    Task<IEnumerable<RoomDto>> GetByIdsAsync(IEnumerable<Guid> ids);
    Task<IEnumerable<RoomDto>> CreateBulkAsync(IEnumerable<RoomDto> dtos);
    Task<int> DeleteBulkAsync(IEnumerable<Guid> ids);
}