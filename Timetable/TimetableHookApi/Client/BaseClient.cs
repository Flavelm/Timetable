using System.Text;
using TimetableHookApi.Services;

namespace TimetableHookApi.Client;

public abstract class BaseClient(HttpClient client, IJsonSerializerOptions serializerOptions) : IDisposable
{
    protected async Task SendChanges(HttpRequestMessage request, string body, CancellationToken cancellationToken)
    {
        request.Content = new StringContent(body, Encoding.UTF8, "application/json");
        await client.SendAsync(request, cancellationToken);
    }
    
    internal async Task<T> Receive<T>(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        try
        {
            var response = await client.SendAsync(request, cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                T? objects =
                    await response.Content.ReadFromJsonAsync<T>(serializerOptions.Options, cancellationToken);
                if (objects is null)
                    throw new HttpRequestException("No T found");
                return objects;
            }
            
            throw new HttpRequestException(
                $"Response status code does not indicate success: {(int)response.StatusCode} ({response.StatusCode}).");
        }
        catch (Exception e)
        {
            throw e;
        }
    }
    
    public void Dispose()
    {
        client.Dispose();
    }
}