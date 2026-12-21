using System.Text.Json;
using TimetableHookApi.Contexts;
using TimetableHookApi.DtoMapping;
using TimetableHookApi.Models.ChangeTracker;
using TimetableHookApi.Services;

namespace TimetableHookApi.Client;

public class HookClient(
    ILogger<HookClient> logger, 
    HttpClient client, 
    IServiceProvider sp) 
    : BaseClient(client, sp.GetRequiredService<IJsonSerializerOptions>()), IHookClient
{
    public Task SendChanges(IDifferenceList[] differences, CancellationToken cancellationToken)
    {
        using IServiceScope scope = sp.CreateScope();
        
        HookContext context = scope.ServiceProvider.GetRequiredService<HookContext>();
            
        var start = DateTime.Now;
        List<Task> sendTasks = new();

        int hooksCount = 0;
        
        foreach (var hook in context.Hook)
        {
            foreach (var difference in differences)
            {
                if (cancellationToken.IsCancellationRequested)
                    throw new TaskCanceledException();
                try
                {
                    logger.LogInformation("Sending changes to {}", hook.Url);

                    CancellationTokenSource tokenSource0 = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                    
                    sendTasks.Add(Task.Run(async () =>
                    {
                        try
                        {
                            var obj = difference.ToDto();
                            string serialized = JsonSerializer.Serialize(obj);
                            await SendChanges(hook.AsHttpRequest, serialized, tokenSource0.Token);
                        }
                        catch (Exception e)
                        {
                            logger.LogWarning(e, "Failed send changes to {}", hook.Url);
                        }
                    }, tokenSource0.Token));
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