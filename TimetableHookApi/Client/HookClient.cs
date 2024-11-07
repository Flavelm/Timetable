using System.Text;
using TimetableHookApi.Contexts;
using TimetableHookApi.Models;

namespace TimetableHookApi.Client;

public class HookClient(ILogger<HookClient> logger, HttpClient client, IServiceProvider sp) : BaseClient(client)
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
                    sendTasks.Add(SendChanges(hook.AsHttpRequest, serializedChange, cancellationToken));
                }
                catch (Exception e)
                {
                    logger.LogError("Error while sending task: {}", e);
                }
            }

            hooksCount++;
        }
        
        Task.WaitAll(sendTasks.ToArray(), cancellationToken);
        
        logger.LogInformation("Milliseconds spent on sending {} to {} hooks", (DateTime.Now - start).TotalMilliseconds, hooksCount);
        return Task.CompletedTask;
    }
}