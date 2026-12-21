using Microsoft.Extensions.Options;
using Time.Options;

namespace Time.Client;

public class ScriptClient(
    IOptions<TimetableClientOptions> opt, 
    HttpClient client,
    ILogger<ScriptClient> logger
    )
{
    public async Task<string?> GetTimetableScript()
    {
        if (opt.Value is null or { ScriptUrl: null })
            throw new ArgumentException("TimetableClientOptions cannon be null", nameof(TimetableClientOptions.ScriptUrl));
        
        var req = new HttpRequestMessage
        {
            RequestUri = new Uri(opt.Value.ScriptUrl)
        };

        HttpResponseMessage resp;
        try
        {
            resp = await client.SendAsync(req);
            if (resp.IsSuccessStatusCode)
                return await resp.Content.ReadAsStringAsync();
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unable to download script");
        }
        return null;
    }
}