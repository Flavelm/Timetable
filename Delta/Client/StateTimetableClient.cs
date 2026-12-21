using Delta.Models;
using Delta.Options;
using Delta.Services;
using Dto.Timetable;
using Microsoft.Extensions.Options;

namespace Delta.Client;

public class StateTimetableClient(
    HttpClient client,
    IOptions<StateTimetableClientOptions> options) 
    : BaseClient(client), ITimetableClient
{
    public Task<IAsyncEnumerable<GroupDto?>> ReceiveGroups(CancellationToken cancellationToken) =>
        GetStream<GroupDto>(options.Value.Meta.Groups ?? "Group", cancellationToken);

    public Task<IAsyncEnumerable<TeacherDto?>> ReceiveTeachers(CancellationToken cancellationToken) =>
        GetStream<TeacherDto>(options.Value.Meta.Teachers ?? "Teacher", cancellationToken);

    public Task<IAsyncEnumerable<RoomDto?>> ReceiveRooms(CancellationToken cancellationToken) =>
        GetStream<RoomDto>(options.Value.Meta.Rooms ?? "Room", cancellationToken);

    public Task<IAsyncEnumerable<WeekDto?>> ReceiveWeeks(CancellationToken cancellationToken) =>
        GetStream<WeekDto>(options.Value.Meta.Weeks ?? "Week", cancellationToken);

    public async Task<IAsyncEnumerable<LessonDto?>> ReceiveTimetableBy(TimetableClientFilter filter, CancellationToken cancellationToken)
    {
        filter.Validate();
        var query = new List<string>();

        // Передаём только даты. Lesson API сам вернёт все уроки для всех групп за этот период.
        if (filter.DateRange.HasValue)
        {
            query.Add($"FilterDto.Week.StartWeek={filter.DateRange.Value.StartDate:yyyy-MM-dd}");
            query.Add($"FilterDto.Week.EndWeek={filter.DateRange.Value.EndDate:yyyy-MM-dd}");
        }

        var path = options.Value.Main.Groups ?? "Lesson";
        var separator = path.Contains('?') ? "&" : "?";
        var url = query.Count > 0 ? $"{path}{separator}{string.Join("&", query)}" : path;

        return await GetStream<LessonDto>(url, cancellationToken);
    }

    private Task<IAsyncEnumerable<T?>> GetStream<T>(string path, CancellationToken cancellationToken)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, path);
        return ReceiveStream<T>(request, cancellationToken);
    }
}