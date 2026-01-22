using Delta.Models;
using Delta.Options;
using Dto.Timetable;
using Microsoft.Extensions.Options;

namespace Delta.Client;

public class StateTimetableClient(
    HttpClient client,
    IOptions<SourceTimetableClientOptions> options) : ITimetableClient
{
    public Task<IAsyncEnumerable<GroupDto?>> ReceiveGroups(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IAsyncEnumerable<TeacherDto?>> ReceiveTeachers(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IAsyncEnumerable<RoomDto?>> ReceiveRooms(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IAsyncEnumerable<WeekDto?>> ReceiveWeeks(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IAsyncEnumerable<LessonDto?>> ReceiveTimetableBy(TimetableClientFilter filter, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}