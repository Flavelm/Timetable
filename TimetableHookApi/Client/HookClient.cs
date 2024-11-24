using TimetableHookApi.Contexts;

namespace TimetableHookApi.Client;

public class HookClient(ILogger<HookClient> logger, HttpClient client, IServiceProvider sp) : BaseClient(client), IHookClient
{
    public Task BroadcastToHooks(string[] serializedChanges, CancellationToken cancellationToken)
    {
        using IServiceScope scope = sp.CreateScope();
        
        HookContext context = scope.ServiceProvider.GetRequiredService<HookContext>();
            
        var start = DateTime.Now;
        List<Task> sendTasks = new();

        int hooksCount = 0;
        
        foreach (var hook in context.Hook)
        {
            foreach (var serializedChange in serializedChanges)
            {
                try
                {
                    logger.LogInformation("Sending changes to {}", hook.Url);

                    async Task SendChangesAsync()
                    {
                        CancellationTokenSource tokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                        try
                        {
                            await SendChanges(hook.AsHttpRequest, serializedChange, tokenSource.Token);
                        }
                        catch (Exception e)
                        {
                            logger.LogWarning(e, "Failed send changes to {}", hook.Url);
                        }
                    }
                    
                    sendTasks.Add(SendChangesAsync());
                }
                catch (Exception e)
                {
                    logger.LogError("Error while sending task: {}", e);
                }
            }

            hooksCount++;
        }

        CancellationTokenSource tokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        
        Task.WaitAll(sendTasks.ToArray(), tokenSource.Token);
        
        logger.LogInformation("Milliseconds spent on sending {} to {} hooks", (DateTime.Now - start).TotalMilliseconds, hooksCount);
        return Task.CompletedTask;
    }
}