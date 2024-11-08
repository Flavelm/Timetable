using System.Diagnostics;
using TimetableDto.Timetable;

namespace TimetableHookApi.Client;

public class TimetableClient(HttpClient client, IConfiguration configuration) : BaseClient(client), ITimetableClient
{
    private string Format(string key, Func<string, string> format)
    {
        string url = configuration[key] ?? string.Empty;
        if (string.IsNullOrEmpty(url))
            throw new ArgumentException("You must set the MainSub group URL");
        return format(url);
    }
    
    public async Task<List<GroupDto>> ReceiveGroups(CancellationToken cancellationToken)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, configuration["MetaSub:Groups"]);
        return await Receive<List<GroupDto>>(request, cancellationToken);
    }
    
    public async Task<List<TeacherDto>> ReceiveTeachers(CancellationToken cancellationToken)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, configuration["MetaSub:Teachers"]);
        return await Receive<List<TeacherDto>>(request, cancellationToken);
    }
    
    public async Task<List<RoomDto>> ReceiveRooms(CancellationToken cancellationToken)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, configuration["MetaSub:Rooms"]);
        return await Receive<List<RoomDto>>(request, cancellationToken);
    }
    
    public async Task<List<WeekDto>> ReceiveWeeks(CancellationToken cancellationToken)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, configuration["MetaSub:Weeks"]);
        return await Receive<List<WeekDto>>(request, cancellationToken);
    }

    public async Task<List<TimetableLessonDto>> ReceiveTimetableBy(ClientFilter filter, CancellationToken ct = default)
    {
        filter.Validate();
        if (filter.GroupId is { } groupId)
            return await ReceiveTimetableByGroup(groupId, filter.WeekDto.StartWeek, ct);
        if (filter.TeacherId is { } teacherId)
            return await ReceiveTimetableByTeacher(teacherId, filter.WeekDto.StartWeek, ct);
        if (filter.RoomId is { } roomId)
            return await ReceiveTimetableByRoom(roomId, filter.WeekDto.StartWeek, ct);
        throw new UnreachableException("Unreachable is reached");
    }
    
    public async Task<List<TimetableLessonDto>> ReceiveTimetableByGroup(int groupId, string startDate, CancellationToken cancellationToken = default)
    {
        string url = Format("MainSub:Groups", s => 
            s.Replace("{group_id}", groupId.ToString()).Replace("{start_date}", startDate));
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        return await Receive<List<TimetableLessonDto>>(request, cancellationToken);
    }
    
    public async Task<List<TimetableLessonDto>> ReceiveTimetableByTeacher(int teacherId, string startDate, CancellationToken cancellationToken = default)
    {
        string url = Format("MainSub:Teachers", s => 
            s.Replace("{teacher_id}", teacherId.ToString()).Replace("{start_date}", startDate));
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        return await Receive<List<TimetableLessonDto>>(request, cancellationToken);
    }
    
    public async Task<List<TimetableLessonDto>> ReceiveTimetableByRoom(int roomId, string startDate, CancellationToken cancellationToken = default)
    {
        string url = Format("MainSub:Rooms", s => 
            s.Replace("{room_id}", roomId.ToString()).Replace("{start_date}", startDate));
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        return await Receive<List<TimetableLessonDto>>(request, cancellationToken);
    }
}