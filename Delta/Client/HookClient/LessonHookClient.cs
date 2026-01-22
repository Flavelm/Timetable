using Dto.Converters;

namespace Delta.Client.HookClient;

public class LessonHookClient(HttpClient client) : IHookClient
{
    public Task SendChangesAsync(IDto o, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}