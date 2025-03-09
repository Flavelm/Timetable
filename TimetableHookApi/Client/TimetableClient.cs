using System.Diagnostics;
using System.Globalization;
using TimetableDto.Hook;
using TimetableHookApi.Client.Filter;
using TimetableHookApi.Models.Timetable;
using TimetableHookApi.Services;

namespace TimetableHookApi.Client;

public class TimetableClient(
    HttpClient client, 
    IConfiguration configuration, 
    IServiceProvider sp)
    : BaseClient(client, sp.GetRequiredService<IJsonSerializerOptions>()), ITimetableClient
{
    private string Format(string key, Func<string, string> format)
    {
        string url = configuration[key] ?? string.Empty;
        if (string.IsNullOrEmpty(url))
            throw new ArgumentException("You must set the MainSub group URL");
        return format(url);
    }
    
    public async Task<List<GroupModel>> ReceiveGroups(CancellationToken cancellationToken)
    {
        var endpoint = configuration["MetaSub:Groups"];
        if (endpoint == null)
            throw new ArgumentException("Endpoint required!");

        var now = DateTime.Now;
        var nextMouth = now.AddMonths(1);

        endpoint = string.Format(CultureInfo.InvariantCulture, endpoint, [now, nextMouth]);
        
        var request = new HttpRequestMessage(HttpMethod.Get, endpoint);
        return await Receive<List<GroupModel>>(request, cancellationToken);
    }
    
    public async Task<List<TeacherModel>> ReceiveTeachers(CancellationToken cancellationToken)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, configuration["MetaSub:Teachers"]);
        return await Receive<List<TeacherModel>>(request, cancellationToken);
    }
    
    public async Task<List<RoomModel>> ReceiveRooms(CancellationToken cancellationToken)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, configuration["MetaSub:Rooms"]);
        return await Receive<List<RoomModel>>(request, cancellationToken);
    }
    
    public async Task<List<WeekModel>> ReceiveWeeks(CancellationToken cancellationToken)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, configuration["MetaSub:Weeks"]);
        return await Receive<List<WeekModel>>(request, cancellationToken);
    }

    public async Task<List<LessonModel>> ReceiveTimetableBy(TimetableClientFilter filter, CancellationToken ct = default)
    {
        filter.Validate();
        if (filter.GroupId is { } groupId)
            return await ReceiveTimetableByGroup(groupId, filter.Week.ToTypedDto().StartWeek, ct);
        if (filter.TeacherId is { } teacherId)
            return await ReceiveTimetableByTeacher(teacherId, filter.Week.ToTypedDto().StartWeek, ct);
        if (filter.RoomId is { } roomId)
            return await ReceiveTimetableByRoom(roomId, filter.Week.ToTypedDto().StartWeek, ct);
        throw new UnreachableException("Unreachable is reached");
    }

    public async Task<List<T>> ReceiveBy<T>(IClientFilter filter, CancellationToken cancellationToken)
    {
        switch (filter)
        {
            case MetaClientFilter metaFilter:
                return metaFilter.Type switch
                {
                    DtoType.Group => (await ReceiveGroups(cancellationToken)).Cast<T>().ToList(),
                    DtoType.Teacher => (await ReceiveTeachers(cancellationToken)).Cast<T>().ToList(),
                    DtoType.Room => (await ReceiveRooms(cancellationToken)).Cast<T>().ToList(),
                    DtoType.Week => (await ReceiveWeeks(cancellationToken)).Cast<T>().ToList(),
                    _ => throw new ArgumentOutOfRangeException()
                };
            case TimetableClientFilter timetableFilter:
                return (await ReceiveTimetableBy(timetableFilter, cancellationToken)).Cast<T>().ToList();
            default: throw new ArgumentOutOfRangeException();
        }
    }

    public async Task<List<LessonModel>> ReceiveTimetableByGroup(int groupId, string startDate, CancellationToken cancellationToken = default)
    {
        string url = Format("MainSub:Groups", s => 
            s.Replace("{group_id}", groupId.ToString()).Replace("{start_date}", startDate));
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        return await Receive<List<LessonModel>>(request, cancellationToken);
    }
    
    public async Task<List<LessonModel>> ReceiveTimetableByTeacher(int teacherId, string startDate, CancellationToken cancellationToken = default)
    {
        string url = Format("MainSub:Teachers", s => 
            s.Replace("{teacher_id}", teacherId.ToString()).Replace("{start_date}", startDate));
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        return await Receive<List<LessonModel>>(request, cancellationToken);
    }
    
    public async Task<List<LessonModel>> ReceiveTimetableByRoom(int roomId, string startDate, CancellationToken cancellationToken = default)
    {
        string url = Format("MainSub:Rooms", s => 
            s.Replace("{room_id}", roomId.ToString()).Replace("{start_date}", startDate));
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        return await Receive<List<LessonModel>>(request, cancellationToken);
    }
}