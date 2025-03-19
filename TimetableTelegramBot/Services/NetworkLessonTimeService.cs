using System.Text.Json;
using System.Text.RegularExpressions;
using Jint;
using Jint.Native;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TimetableTelegramBot.Client;
using TimetableTelegramBot.Model.Timetable;
using TimetableTelegramBot.Options;

namespace TimetableTelegramBot.Services;

public class NetworkLessonTimeService : IHostedService, ILessonTimeService
{
    public IDictionary<DayOfWeek, string> DayOfWeekName 
        => throw new InvalidOperationException();
    public LessonDayModel Default 
        => throw new InvalidOperationException();
    public IDictionary<DayOfWeek, LessonDayModel> Days 
        => throw new InvalidOperationException();
    
    private const string TimePatten = @"[0-9]?[0-9]\:[0-9][0-9]";
    private readonly Regex _regexTimePattern = new(TimePatten);

    private readonly object _lockEngine = new();

    private readonly ILogger<NetworkLessonTimeService> _logger;
    private readonly IConfiguration _configuration;
    private readonly TimetableClient _client;
    private readonly IExceptionReport _report;
    
    private readonly Dictionary<LessonModel, LessonTimeModel> _cache = new();

    private string? _scriptPastState { get; set; }
    
    private Timer _timer;
    private Engine? _engine;

    public NetworkLessonTimeService(ILogger<NetworkLessonTimeService> logger, IConfiguration configuration, TimetableClient client, IExceptionReport report)
    {
        _logger = logger;
        _configuration = configuration;
        _client = client;
        _report = report;
    }

    private async Task ReloadEngine()
    {
        string? script = null;
        try
        {
            script = await _client.GetTimetableScript();
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error downloading time resolver script");
            _report.Report(e);
        }
        
        int? pastHash = _scriptPastState?.GetHashCode();
        int? currentHash = script?.GetHashCode();
        if (pastHash != null && currentHash != null && pastHash.Value == currentHash.Value)
        {
            _logger.LogInformation("Script not changed. Cancel restart js engine");
            return;
        }
        
        try
        {
            if (script == null)
                throw new Exception("Script is null!!!");
            var jsEngine = new Engine();

            jsEngine.SetValue("$", new Action<object>(_ => { }));
            jsEngine.Execute(script);
            jsEngine.Execute("function getTimeHelper(jsonAsStr) { return getTime(JSON.parse(jsonAsStr)); }");

            lock (_cache)
            {
                _cache.Clear();
            }

            lock (_lockEngine)
            {
                _engine?.Dispose();
                _engine = jsEngine;
            }
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error executing time resolver script");
            _report.Report(e);
        }
    }
    
    public Task StartAsync(CancellationToken cancellationToken)
    {
        TimeSpan? span = _configuration.GetSection("BetweenTimeReceive").Get<TimeSpan>();
        if (!span.HasValue)
            throw new ArgumentException("BetweenTimeReceive is required!");
        _timer = new Timer(
            _ => ReloadEngine().ConfigureAwait(true).GetAwaiter(),
            null,
            TimeSpan.Zero,
            span.Value);
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _timer.Dispose();
        return Task.CompletedTask;
    }
    
    public LessonTimeModel? GetTime(LessonModel model)
    {
        lock (_cache)
        {
            if (_cache.TryGetValue(model, out var lessonTimeModel))
                return lessonTimeModel;
        }

        if (_engine == null)
        {
            _report.Report(new Exception("JavaScript engine is uninitialized"));
            return null;
        }
        
        //yyyy-MM-dd
        JsValue value;
        lock (_lockEngine)
        {
            string jsObject = JsonSerializer.Serialize(model.ToDto());
            
            value = _engine.Invoke("getTimeHelper", jsObject);
        }
        if (!value.IsString())
            throw new Exception($"What is it? {value.Type}");
        string valueStr = value.ToString();

        MatchCollection matches = _regexTimePattern.Matches(valueStr);
        if (matches.Count != 2)
        {
            return null;
        }

        LessonTimeModel lTimeModel = LessonTimeModel.From(new LessonTimeOptions
        {
            From = matches[0].Value,
            To = matches[1].Value
        });
        
        lock (_cache)
        {
            _cache[model] = lTimeModel;
        }

        return lTimeModel;
    }

    public LessonTimeModel? GetTime(DayOfWeek dayOfWeek, int ordinalNumber) => throw new InvalidOperationException();

}