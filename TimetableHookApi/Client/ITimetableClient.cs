using TimetableDto.Timetable;
using TimetableHookApi.Client.Filter;
using TimetableHookApi.Models.Timetable;

namespace TimetableHookApi.Client;

public interface ITimetableClient
{
    public Task<List<GroupModel>> ReceiveGroups(CancellationToken cancellationToken);
    public Task<List<TeacherModel>> ReceiveTeachers(CancellationToken cancellationToken);
    public Task<List<RoomModel>> ReceiveRooms(CancellationToken cancellationToken);
    public Task<List<WeekModel>> ReceiveWeeks(CancellationToken cancellationToken);
    public Task<List<LessonModel>> ReceiveTimetableBy(TimetableClientFilter filter, CancellationToken ct = default);
    public Task<List<T>> ReceiveBy<T>(IClientFilter filter, CancellationToken cancellationToken);
    public Task<List<LessonModel>> ReceiveTimetableByGroup(int groupId, string startDate,
        CancellationToken cancellationToken = default);
    public Task<List<LessonModel>> ReceiveTimetableByTeacher(int teacherId, string startDate,
        CancellationToken cancellationToken = default);
    public Task<List<LessonModel>> ReceiveTimetableByRoom(int roomId, string startDate,
        CancellationToken cancellationToken = default);
}