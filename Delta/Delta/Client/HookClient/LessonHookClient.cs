using System.Text.Json;
using Dto.Converters;
using Dto.Delta;
using Dto.Timetable;

namespace Delta.Client.HookClient;

public class LessonHookClient(
    ILogger<LessonHookClient> logger, 
    HttpClient client) 
    : IHookClient
{
    private const string ControllerPath = "Difference/";

    public async Task SendChangesAsync(IDto o, CancellationToken cancellationToken)
    {
        string actionPath = o switch
        {
            DifferenceList<LessonDto>  => "Lessons",
            DifferenceList<GroupDto>   => "Groups",
            DifferenceList<TeacherDto> => "Teachers",
            DifferenceList<RoomDto>    => "Rooms",
            DifferenceList<WeekDto>    => "Weeks",
                                     _ => throw new NotSupportedException($"Type {o.GetType().Name} is not supported.")
        };
        
        if (client.BaseAddress == null)
        {
            throw new InvalidOperationException("HttpClient.BaseAddress must be configured.");
        }

        var controllerUri = new Uri(client.BaseAddress, ControllerPath);
        var requestUri = new Uri(controllerUri, actionPath);

        Task<HttpResponseMessage> response = null;
        
        switch (o)
        {
            case DifferenceList<LessonDto> lesson:
                if (logger.IsEnabled(LogLevel.Trace))
                {
                    logger.LogTrace(
                        "Sending lessons... {}", JsonSerializer.Serialize(lesson));
                }
                response = client.PostAsJsonAsync(requestUri, lesson, new JsonSerializerOptions(), cancellationToken);
                break;
            case DifferenceList<GroupDto> group:
                response = client.PostAsJsonAsync(requestUri, group, cancellationToken);
                break;
            case DifferenceList<TeacherDto> teacher:
                response = client.PostAsJsonAsync(requestUri, teacher, cancellationToken);
                break;
            case DifferenceList<RoomDto> rooms:
                response = client.PostAsJsonAsync(requestUri, rooms, cancellationToken);
                break;
            case DifferenceList<WeekDto> weeks:
                response = client.PostAsJsonAsync(requestUri, weeks, cancellationToken);
                break;
            default:
                throw new NotSupportedException($"Type {o.GetType().Name} is not supported.");
        }
        
        HttpResponseMessage responseMessage = await response.ConfigureAwait(false);

        responseMessage.EnsureSuccessStatusCode();
    }
}