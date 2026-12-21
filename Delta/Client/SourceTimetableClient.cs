using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Delta.Models;
using Delta.Options;
using Delta.Services;
using Dto.Timetable;
using Dto.Converters;
using Dto.Types;
using Microsoft.Extensions.Options;

namespace Delta.Client;

public class SourceTimetableClient(
    ILogger<SourceTimetableClient> logger,
    HttpClient client,
    IOptions<SourceTimetableClientOptions> options)
    : BaseClient(client), ITimetableClient
{
    public Task<IAsyncEnumerable<GroupDto?>> ReceiveGroups(CancellationToken cancellationToken)
    {
        var endpoint = options.Value.Meta.Groups;
        if (endpoint == null)
            throw new ArgumentException("Endpoint required!", nameof(endpoint));
            
        var now = DateTime.Now;
        var nextMonth = now.AddMonths(1);
        endpoint = string.Format(CultureInfo.InvariantCulture, endpoint, [now, nextMonth]);

        return GetMappedStream<Dto.Source.GroupDto, GroupDto>(
            endpoint, 
            SourceMappers.Group.Convert, 
            cancellationToken);
    }

    public Task<IAsyncEnumerable<TeacherDto?>> ReceiveTeachers(CancellationToken cancellationToken) =>
         GetMappedStream<Dto.Source.TeacherDto, TeacherDto>(
             options.Value.Meta.Teachers, 
             SourceMappers.Teacher.Convert, 
             cancellationToken);

    public Task<IAsyncEnumerable<RoomDto?>> ReceiveRooms(CancellationToken cancellationToken) =>
        GetMappedStream<Dto.Source.RoomDto, RoomDto>(
            options.Value.Meta.Rooms, 
            SourceMappers.Room.Convert, 
            cancellationToken);

    public Task<IAsyncEnumerable<WeekDto?>> ReceiveWeeks(CancellationToken cancellationToken) =>
         GetMappedStream<Dto.Source.WeekDto, WeekDto>(
             options.Value.Meta.Weeks, 
             SourceMappers.Week.Convert, 
             cancellationToken);

    public Task<IAsyncEnumerable<LessonDto?>> ReceiveTimetableBy(TimetableClientFilter filter, CancellationToken ct = default)
    {
        filter.Validate();
        
        if (filter is { GroupId: not null, DateRange: not null })
            return ReceiveLessonsByGroup(filter.GroupId, filter.DateRange.Value, ct);
            
        throw new ArgumentException($"{filter.GroupId} or {nameof(filter.DateRange)} null or {nameof(filter.TeacherId)}, {nameof(filter.RoomId)} is not supported", nameof(filter));
    }

    private async Task<IAsyncEnumerable<LessonDto?>> ReceiveLessonsByGroup(int[] groupId, DateRangeModel date, CancellationToken ct)
    {
        var streams = new List<IAsyncEnumerable<LessonDto?>>();
        string baseUri = string.Format(options.Value.Main.Groups, string.Join(',', groupId));
            
        foreach (var dateOnly in date)
        {
            string uri = string.Format(baseUri, dateOnly.ToString("O", CultureInfo.InvariantCulture));
            var stream = await GetMappedStream<Dto.Source.LessonDto, LessonDto>(uri, SourceMappers.Lesson.Convert, ct).ConfigureAwait(false);
            streams.Add(stream);
        }
        
        return new MergeAsyncEnumerable<LessonDto?>(streams.ToArray());
    }

    private async Task<IAsyncEnumerable<TTarget?>> GetMappedStream<TSource, TTarget>(
        string? path, 
        Func<TSource, TTarget> converter, 
        CancellationToken ct)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, path);
        var sourceStream = await ReceiveStream<TSource>(request, ct);
        return MapStream(sourceStream, converter, ct);
    }

    private async IAsyncEnumerable<TTarget?> MapStream<TSource, TTarget>(
        IAsyncEnumerable<TSource?> stream, 
        Func<TSource, TTarget> converter, 
        [EnumeratorCancellation] CancellationToken ct)
    {
        await foreach (var item in stream.WithCancellation(ct))
        {
            TTarget? target = item is not null ? converter(item) : default;
            yield return target;
        }
    }
}