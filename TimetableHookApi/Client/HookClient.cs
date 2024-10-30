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
        
        foreach (var hook in context.Hook)
            foreach (var serializedChange in serializedChanges)
                try
                {
                    sendTasks.Add(SendChanges(hook.AsHttpRequest, serializedChange, cancellationToken));
                }
                catch (Exception e)
                {
                    logger.LogError("Error while sending task: {}", e);
                }
        
        Task.WaitAll(sendTasks.ToArray(), cancellationToken);
        
        logger.LogInformation("Milliseconds spent on sending {}", (DateTime.Now - start).TotalMilliseconds);
        return Task.CompletedTask;
    }
}