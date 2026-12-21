using Dto.Converters;
using Dto.Delta;
using Dto.Timetable;

namespace Delta.Client.HookClient;

public class TimeHookClient(HttpClient client, ILogger<TimeHookClient> logger) : IHookClient
{
    private const string ControllerPath = "Time/";

    public async Task SendChangesAsync(IDto o, CancellationToken cancellationToken)
    {
        return;
        logger.LogInformation("Send ChangesAsync {ClientName}", nameof(TimeHookClient));

        if (o is not DifferenceList<LessonDto> diff)
        {
            logger.LogWarning("Type {TypeName} is not supported for TimeHookClient", o.GetType().Name);
            return;
        }

        if (diff.Removed.Count > 0)
        {
            var idsToDelete = diff.Removed.Select(x => new Hash.Lesson(x).ComputeKey()).ToList();
            await DeleteTimesAsync(idsToDelete, cancellationToken);
        }

        if (diff.Added.Count > 0)
        {
            foreach (var addedLesson in diff.Added)
            {
                await PostLessonTimeAsync(addedLesson, cancellationToken);
            }
        }
    }

    private async Task PostLessonTimeAsync(LessonDto lesson, CancellationToken cancellationToken)
    {
        var requestUri = GetAbsoluteUri(string.Empty);
        var response = await client.PostAsJsonAsync(requestUri, lesson, cancellationToken);
        
        response.EnsureSuccessStatusCode();
    }

    private async Task DeleteTimesAsync(List<Guid> ids, CancellationToken cancellationToken)
    {
        var requestUri = GetAbsoluteUri(string.Empty);

        using var request = new HttpRequestMessage(HttpMethod.Delete, requestUri);
        request.Content = JsonContent.Create(ids);

        var response = await client.SendAsync(request, cancellationToken);
        
        response.EnsureSuccessStatusCode();
    }

    private Uri GetAbsoluteUri(string relativePath)
    {
        if (client.BaseAddress == null)
        {
            throw new InvalidOperationException("HttpClient.BaseAddress must be configured.");
        }

        var controllerUri = new Uri(client.BaseAddress, ControllerPath);
        return string.IsNullOrEmpty(relativePath) 
            ? controllerUri 
            : new Uri(controllerUri, relativePath);
    }
}