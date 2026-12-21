using TimetableHookApi.Client;
using TimetableHookApi.Client.Filter;

namespace TimetableHookApi.Services;

public class ClientReceiver(IServiceScopeFactory scopeFactory) : IChangeTrackerReceiver
{
    public async Task<IEnumerable<T>> ReceiveAsync<T>(IClientFilter filter, CancellationToken cancellationToken)
    {
        using var sp = scopeFactory.CreateScope();
        var client = sp.ServiceProvider.GetRequiredService<ITimetableClient>();
        return await client.ReceiveBy<T>(filter, cancellationToken);
    }
}