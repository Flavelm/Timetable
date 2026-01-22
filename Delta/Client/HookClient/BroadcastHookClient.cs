using Dto.Converters;
using Dto.Hook;

namespace Delta.Client.HookClient;

public class BroadcastHookClient(
    ILogger<BroadcastHookClient> logger,
    [FromKeyedServices("Lesson")] IHookClient lessonHookClient,
    [FromKeyedServices("Time")] IHookClient timeHookClient
    ) : IHookClient
{
    private IHookClient[] HookClient { get; } = [lessonHookClient, timeHookClient];
    
    public async Task SendChangesAsync(IDto dto, CancellationToken cancellationToken)
    {
        List<Task> tasks = new List<Task>();
        foreach (var client in HookClient)
        {
            try
            {
                tasks.Add(client.SendChangesAsync(dto, cancellationToken));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
            }
        }
        try
        {
            Task.WaitAll(tasks.ToArray(), cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
        }
    }
}