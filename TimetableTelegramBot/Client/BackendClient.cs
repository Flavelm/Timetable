using System.Net;
using System.Net.Http.Json;
using TimetableDto.Timetable;

namespace TimetableTelegramBot.Client;

public class BackendClient(HttpClient client)
{
    private async Task<T?> ReceiveAsync<T>(string url, CancellationToken cancellationToken)
    {
        var httpResponse = await client.SendAsync(new HttpRequestMessage(HttpMethod.Get, url), cancellationToken);
        
        if (httpResponse.StatusCode != HttpStatusCode.OK)
            throw new Exception($"Failed to receive response from server: {httpResponse.StatusCode}");

        return await httpResponse.Content.ReadFromJsonAsync<T>();
    }
    
    public async Task<List<TimetableLessonDto>?> ReceiveTimetable(CancellationToken cancellationToken)
    {
        return await ReceiveAsync<List<TimetableLessonDto>>("/timetable", cancellationToken);
    }
    
    public async Task<List<TimetableLessonDto>?> ReceiveGroups(CancellationToken cancellationToken)
    {
        return await ReceiveAsync<List<TimetableLessonDto>>("/groups", cancellationToken);
    }
    
    public async Task<List<TimetableLessonDto>?> ReceiveTeachers(CancellationToken cancellationToken)
    {
        return await ReceiveAsync<List<TimetableLessonDto>>("/teachers", cancellationToken);
    }

    public async Task<List<TimetableLessonDto>?> ReceiveRooms(CancellationToken cancellationToken)
    {
        return await ReceiveAsync<List<TimetableLessonDto>>("/rooms", cancellationToken);
    }

    public async Task<List<TimetableLessonDto>?> ReceiveWeeks(CancellationToken cancellationToken)
    {
        return await ReceiveAsync<List<TimetableLessonDto>>("/weeks", cancellationToken);
    }
}