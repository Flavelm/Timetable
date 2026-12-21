using System.Text;
using System.Text.Json;

namespace Delta.Client;

public abstract class BaseClient(HttpClient client, JsonSerializerOptions? serializerOptions = null)
{
    protected async Task SendChanges(HttpRequestMessage request, string body, CancellationToken cancellationToken)
    {
        request.Content = new StringContent(body, Encoding.UTF8, "application/json");
        await client.SendAsync(request, cancellationToken);
    }
    
    internal async Task<T> Receive<T>(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var response = await client.SendAsync(request, cancellationToken);
        if (response.IsSuccessStatusCode)
        {
            T? objects =
                await response.Content.ReadFromJsonAsync<T>(serializerOptions, cancellationToken);
            if (objects is null)
                throw new HttpRequestException("No T found");
            return objects;
        }
            
        throw new HttpRequestException(
            $"Response status code does not indicate success: {(int)response.StatusCode} ({response.StatusCode}).");
    }
    
    internal async Task<IAsyncEnumerable<T?>> ReceiveStream<T>(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var response = await client.SendAsync(request, cancellationToken);
        if (response.IsSuccessStatusCode)
        {
            return response.Content.ReadFromJsonAsAsyncEnumerable<T>(serializerOptions, cancellationToken);
        }

        throw new HttpRequestException(
            $"Response status code does not indicate success: {(int)response.StatusCode} ({response.StatusCode}).");
    }
}