using Enyim.Caching;
using Time.Client;

namespace Time.Service;

// using Enyim.Caching;
// using Enyim.Caching.Memcached;
using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

public class CachedScriptProvider(
    ILogger<CachedScriptProvider> logger,
    ScriptClient client,
    IMemcachedClient cache)
    : IScriptProvider
{
    private const string ScriptKey = $"{ILessonTimeCache.CachePrefix}:script";
    private const string ScriptHashKey = $"{ILessonTimeCache.CachePrefix}:script:hash";
    private const string ScriptUpdatedKey = $"{ILessonTimeCache.CachePrefix}:script:updated-at";
    private const int NoExpiration = 0; // memcached: 0 => no TTL

    public DateTime LastUpdateTime { get; private set; } = DateTime.UnixEpoch;

    public async Task<string> GetScriptAsync()
    {
        var scriptOp = await cache.GetAsync<string>(ScriptKey);
        if (scriptOp.Success && !string.IsNullOrEmpty(scriptOp.Value))
        {
            var updOp = await cache.GetAsync<string>(ScriptUpdatedKey);
            if (updOp.Success && updOp.Value != null &&
                DateTime.TryParse(updOp.Value, null, DateTimeStyles.RoundtripKind, out var parsed))
            {
                LastUpdateTime = parsed.ToUniversalTime();
            }
            return scriptOp.Value!;
        }

        var script = await client.GetTimetableScript() ?? throw new Exception("Script is null!!!");

        var nowIso = DateTime.UtcNow.ToString("O");
        var hash = ComputeSha256(script);

        await SetForeverAsync(ScriptKey, script);
        await SetForeverAsync(ScriptHashKey, hash);
        await SetForeverAsync(ScriptUpdatedKey, nowIso);

        LastUpdateTime = DateTime.UtcNow;
        logger.LogInformation("Script fetched from client and stored in memcached.");
        return script;
    }

    public async Task TryUpdateScriptAsync()
    {
        var script = await client.GetTimetableScript() ?? throw new Exception("Script is null!!!");
        var currentHash = ComputeSha256(script);

        var pastHashOp = await cache.GetAsync<string>(ScriptHashKey);
        var pastHash   = pastHashOp.Success ? pastHashOp.Value : null;

        if (!string.IsNullOrEmpty(pastHash) && pastHash == currentHash)
        {
            logger.LogInformation("Script unchanged. Reload skipped.");
            return;
        }

        var nowIso = DateTime.UtcNow.ToString("O");

        await SetForeverAsync(ScriptKey, script);
        await SetForeverAsync(ScriptHashKey, currentHash);
        await SetForeverAsync(ScriptUpdatedKey, nowIso);

        LastUpdateTime = DateTime.UtcNow;
        logger.LogInformation("Script updated and stored in memcached.");
    }

    private async Task SetForeverAsync(string key, object value)
    {
        var res = await cache.SetAsync(key, value, NoExpiration);
        if (!res)
            logger.LogWarning("Memcached SET failed for key {Key}: {StatusCode}", key, res);
    }

    private static string ComputeSha256(string input)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes);
    }
}
