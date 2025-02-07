using TimetableDto.Timetable;
using TimetableHookApi.Client.Filter;

namespace TimetableHookApi.Client;

public interface ITimetableClient
{
    public Task<List<GroupDto>> ReceiveGroups(CancellationToken cancellationToken);
    public Task<List<TeacherDto>> ReceiveTeachers(CancellationToken cancellationToken);
    public Task<List<RoomDto>> ReceiveRooms(CancellationToken cancellationToken);
    public Task<List<WeekDto>> ReceiveWeeks(CancellationToken cancellationToken);
    public Task<List<TimetableLessonDto>> ReceiveTimetableBy(TimetableClientFilter filter, CancellationToken ct = default);
    public Task<List<T>> ReceiveBy<T>(IClientFilter filter, CancellationToken cancellationToken);
    public Task<List<TimetableLessonDto>> ReceiveTimetableByGroup(int groupId, string startDate,
        CancellationToken cancellationToken = default);
    public Task<List<TimetableLessonDto>> ReceiveTimetableByTeacher(int teacherId, string startDate,
        CancellationToken cancellationToken = default);
    public Task<List<TimetableLessonDto>> ReceiveTimetableByRoom(int roomId, string startDate,
        CancellationToken cancellationToken = default);
}