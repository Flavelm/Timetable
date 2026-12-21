using Delta.Models;
using Dto.Timetable;

namespace Delta.Client;

public interface ITimetableClient
{
    public Task<IAsyncEnumerable<GroupDto?>> ReceiveGroups(CancellationToken cancellationToken);
    public Task<IAsyncEnumerable<TeacherDto?>> ReceiveTeachers(CancellationToken cancellationToken);
    public Task<IAsyncEnumerable<RoomDto?>> ReceiveRooms(CancellationToken cancellationToken);
    public Task<IAsyncEnumerable<WeekDto?>> ReceiveWeeks(CancellationToken cancellationToken);
    public Task<IAsyncEnumerable<LessonDto?>> ReceiveTimetableBy(TimetableClientFilter filter, CancellationToken cancellationToken);
}