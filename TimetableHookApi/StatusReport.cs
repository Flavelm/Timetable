using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using TimetableDto.Backend;

namespace TimetableHookApi;

public class StatusReport : IStatus, IHostedService
{
    private readonly ILogger<StatusReport> _logger;
    private readonly HttpClient _client = new();
    private readonly Dictionary<string, string>? _links;

    public BackendStatusDto Status { get; private set; }

    public StatusReport(IConfiguration conf, ILogger<StatusReport> logger)
    {
        logger.LogInformation("StatusReport initialized");
        _links = conf.GetRequiredSection("BackendStatusHooks").GetChildren().ToDictionary(hook => hook.Key, hook => hook.Value)!;
        _logger = logger;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        Report(BackendStatus.Running, ct: cancellationToken);
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        Report(BackendStatus.Stopping, ct: cancellationToken);
        return Task.CompletedTask;
    }

    public void Report(BackendStatus status, object? exception = default)
    {
        Report(status, text: exception?.ToString(), ct: default);
    }

    private void Report(BackendStatus status, string? text = default, CancellationToken ct = default)
    {
        if (_links is null || _links.Count == 0)
            return;
        var dto = new BackendStatusDto
        {
            Status = status,
            Comment = text
        };
        Status = dto;
        var body = JsonSerializer.Serialize(dto);
        
        StringContent content = new StringContent(body, Encoding.UTF8, "application/json");
        foreach (var link in _links) 
        {
            HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Post, link.Value);
            req.Headers.Add("ApiKey", link.Key);
            req.Content = content;
            try
            {
                _logger.LogError($"Report {body}");
                _client.SendAsync(req, ct).ConfigureAwait(true).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send status report");
            }
        }
    }
}