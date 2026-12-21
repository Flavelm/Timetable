using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using TimetableTelegramBot.Options;

namespace TimetableTelegramBot.Telegram;

public class TelegramBotClientFactory(ILogger<TelegramBotClientFactory> logger, IOptions<SecretOptions> secretOptions)
{
    private HttpClient _httpClient;
    private TelegramBotClient? _client;
    
    public TelegramBotClient Create(CancellationToken ct = default)
    {
        if (_client is { })
            return _client;

        string? token = secretOptions.Value.TelegramToken;
        if (token is null)
            throw new NullReferenceException("Telegram bot token is missing");

        WebProxy? proxy = null;
        if (secretOptions.Value.Proxy is { } proxyStr)
            proxy = new WebProxy(new Uri(proxyStr));
        if (proxy is { Address: not null })
            logger.LogInformation("Proxy set to {}", proxy.Address.ToString());
        var httpClientHandler = new HttpClientHandler
        {
            AllowAutoRedirect = false,
            UseProxy = proxy is { },
            Proxy = proxy
        };
        _httpClient = new HttpClient(httpClientHandler);
        
        _client = new TelegramBotClient(
            new TelegramBotClientOptions(token),
            _httpClient,
            ct);
        
        return _client;
    }
}