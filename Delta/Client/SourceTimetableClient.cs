using System.Globalization;
using Delta.Models;
using Delta.Options;
using Delta.Services;
using Dto.Timetable;
using Microsoft.Extensions.Options;

namespace Delta.Client;

public class SourceTimetableClient(
    HttpClient client,
    IOptions<SourceTimetableClientOptions> options)
    : BaseClient(client), ITimetableClient //А не две ли это сущности, MetaSub и MainSub?
{
    public Task<IAsyncEnumerable<GroupDto?>> ReceiveGroups(CancellationToken cancellationToken)
    {
        var endpoint = options.Value.Meta.Groups;
        if (endpoint == null)
            throw new ArgumentException("Endpoint required!", nameof(endpoint));

        var now = DateTime.Now;
        var nextMouth = now.AddMonths(1);

        endpoint = string.Format(CultureInfo.InvariantCulture, endpoint, [now, nextMouth]);
        
        var request = new HttpRequestMessage(HttpMethod.Get, endpoint);
        return ReceiveStream<GroupDto>(request, cancellationToken);
    }
    
    public Task<IAsyncEnumerable<TeacherDto?>> ReceiveTeachers(CancellationToken cancellationToken) => 
        GetStream<TeacherDto>(options.Value.Meta.Teachers, cancellationToken);
    
    public Task<IAsyncEnumerable<RoomDto?>> ReceiveRooms(CancellationToken cancellationToken) =>
        GetStream<RoomDto>(options.Value.Meta.Rooms, cancellationToken);
    
    public Task<IAsyncEnumerable<WeekDto?>> ReceiveWeeks(CancellationToken cancellationToken) => 
        GetStream<WeekDto>(options.Value.Meta.Weeks, cancellationToken);
    
    public Task<IAsyncEnumerable<LessonDto?>> ReceiveTimetableBy(TimetableClientFilter filter, CancellationToken ct = default)
    {
        filter.Validate();
        if (filter is { GroupId: not null, DateRange: not null })
            return ReceiveLessonsByGroup(filter.GroupId, filter.DateRange.Value, ct);
        throw new ArgumentException($"{filter.GroupId} or {nameof(filter.DateRange)} null or {nameof(filter.TeacherId)}, {nameof(filter.RoomId)} is not supported", nameof(filter));
    }

    private async Task<IAsyncEnumerable<LessonDto?>> ReceiveLessonsByGroup(int[] groupId, DateRangeModel date, CancellationToken ct)
    {
        List<IAsyncEnumerable<LessonDto?>> streams = new();
        string uri = string.Format(
            options.Value.Main.Groups, 
            String.Join(',', groupId));
        foreach (var dateOnly in date)
        {
            uri = string.Format(uri, dateOnly);
            var stream = await GetStream<LessonDto>(uri, ct).ConfigureAwait(false);
            streams.Add(stream);
        }
        return new MergeAsyncEnumerable<LessonDto?>(streams.ToArray());
    }

    private Task<IAsyncEnumerable<T?>> GetStream<T>(string? path, CancellationToken cancellationToken)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, path);
        return ReceiveStream<T>(request, cancellationToken);
    }
}