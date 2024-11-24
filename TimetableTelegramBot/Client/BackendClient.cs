using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using TimetableDto.Timetable;

namespace TimetableTelegramBot.Client;

public class BackendClient(HttpClient client)
{
    private async Task<T?> ReceiveAsync<T>(string url, CancellationToken cancellationToken)
    {
        var httpResponse = await client.SendAsync(new HttpRequestMessage(HttpMethod.Get, url), cancellationToken);
        
        if (httpResponse.StatusCode != HttpStatusCode.OK)
            throw new Exception($"Failed to receive response from server: {httpResponse.StatusCode}");

        return await httpResponse.Content.ReadFromJsonAsync<T>(cancellationToken: cancellationToken);
    }
    
    public async Task<List<TimetableLessonDto>?> ReceiveTimetable(CancellationToken cancellationToken)
    {
        return await ReceiveAsync<List<TimetableLessonDto>>("timetable", cancellationToken);
    }
    
    public async Task<List<GroupDto>?> ReceiveGroups(CancellationToken cancellationToken)
    {
        return await ReceiveAsync<List<GroupDto>>("groups", cancellationToken);
    }
    
    public async Task<List<TeacherDto>?> ReceiveTeachers(CancellationToken cancellationToken)
    {
        return await ReceiveAsync<List<TeacherDto>>("teachers", cancellationToken);
    }

    public async Task<List<RoomDto>?> ReceiveRooms(CancellationToken cancellationToken)
    {
        return await ReceiveAsync<List<RoomDto>>("rooms", cancellationToken);
    }

    public async Task<List<WeekDto>?> ReceiveWeeks(CancellationToken cancellationToken)
    {
        return await ReceiveAsync<List<WeekDto>>("weeks", cancellationToken);
    }
}