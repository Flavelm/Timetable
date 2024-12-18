using Microsoft.Extensions.Options;
using TimetableTelegramBot.Options;

namespace TimetableTelegramBot.Client;

public class TimetableClient(IOptions<SecretOptions> opt, HttpClient client)
{
    public async Task<string?> GetTimetableScript()
    {
        if (opt.Value.TimetableClientOptions is null or { ScriptUrl: null })
            throw new ArgumentException("TimetableClientOptions cannon be null", nameof(opt.Value.TimetableClientOptions));
        
        var req = new HttpRequestMessage
        {
            RequestUri = new Uri(opt.Value.TimetableClientOptions.ScriptUrl)
        };
            
        var resp = await client.SendAsync(req);
        if (resp.IsSuccessStatusCode)// && resp.Headers.TryGetValues("Content-Type", out var values))
            //if (values.Contains("application/javascript"))
            return await resp.Content.ReadAsStringAsync();
        return null;
    }
}