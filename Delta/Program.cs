using System.Net;
using System.Net.Http.Headers;
using Delta.Client;
using Delta.Client.HookClient;
using Delta.Options;
using Delta.Services;

AppContext.SetSwitch("Microsoft.AspNetCore.Authentication.SuppressAutoDefaultScheme", true);

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile("appsettings.json")
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
    .AddJsonFile("appsettings.secrets.json", optional: true)
    .AddEnvironmentVariables();

var services = builder.Services;

services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
services.AddEndpointsApiExplorer();
services.AddSwaggerGen();

services.AddOptions<SourceTimetableClientOptions>()
    .BindConfiguration(
        $"Client:{nameof(SourceTimetableClient)}", 
        b => b.ErrorOnUnknownConfiguration = true);
services.AddOptions<StateTimetableClientOptions>()
    .BindConfiguration(
        $"Client:{nameof(StateTimetableClient)}", 
        b => b.ErrorOnUnknownConfiguration = true);
services.AddOptions<LessonHookClientOptions>()
    .BindConfiguration(
        $"Client:{nameof(LessonHookClient)}",
        b => b.ErrorOnUnknownConfiguration = true);
services.AddOptions<TimeHookClientOptions>()
    .BindConfiguration(
        $"Client:{nameof(TimeHookClient)}",
        b => b.ErrorOnUnknownConfiguration = true);

services.AddScoped<IChangeCollector, ChangeCollector>();
services.AddScoped<IComparisonService, ComparisonService>();

services.AddHostedService<TimerTrigger>();

services.AddKeyedScoped<ITimetableClient>("State", (sp, _) => sp.GetRequiredService<StateTimetableClient>());
services.AddKeyedScoped<ITimetableClient>("Source", (sp, _) => sp.GetRequiredService<SourceTimetableClient>());
services.AddKeyedScoped<IHookClient>("Lesson", (sp, _) => sp.GetRequiredService<LessonHookClient>());
services.AddKeyedScoped<IHookClient>("Time", (sp, _) => sp.GetRequiredService<TimeHookClient>());

services.AddScoped<IHookClient, BroadcastHookClient>();

void ConfigureClient<T>(HttpClient hc, string clientName) where T : BaseClientOptions
{
    T? options = builder.Configuration.GetSection($"Client:{clientName}").Get<T>();
    if (options is null or { BaseUri: null })
    {
        throw new ArgumentException($"BaseUri for {clientName} must be set in appsettings.json");
    }
    hc.Timeout = TimeSpan.FromSeconds(45);
    hc.BaseAddress = options.BaseUri;
    hc.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("TimetableHook", "0.1"));
    hc.DefaultRequestHeaders.ConnectionClose = false;
}

HttpMessageHandler ConfigureHandler<T>(string clientName) where T : BaseClientOptions
{
    T? options = builder.Configuration.GetSection($"Client:{clientName}").Get<T>();
    if (options is null)
        return new HttpClientHandler { MaxConnectionsPerServer = options.MaxConnectionsPerServer ?? 16 };
    WebProxy? proxy = null;
    if (options is { Proxy: not null } and { Proxy.Length: > 0 })
    {
        proxy = new WebProxy(options.Proxy);
        if (proxy is { Address.UserInfo.Length: > 0 })
        {
            var auth = proxy.Address.UserInfo.Split(":");
            proxy.Credentials = new NetworkCredential(auth[0], auth[1]);
        }
    }

    return new HttpClientHandler
    {
        UseProxy = proxy is not null,
        Proxy = proxy,
        MaxConnectionsPerServer = options.MaxConnectionsPerServer ?? 16
    };
}

services.AddHttpClient<StateTimetableClient>(client => 
        ConfigureClient<StateTimetableClientOptions>(client, nameof(StateTimetableClient)))
    .ConfigurePrimaryHttpMessageHandler(() => 
        ConfigureHandler<StateTimetableClientOptions>(nameof(StateTimetableClient)));

services.AddHttpClient<SourceTimetableClient>(client => 
        ConfigureClient<StateTimetableClientOptions>(client, nameof(SourceTimetableClient)))
    .ConfigurePrimaryHttpMessageHandler(() => 
        ConfigureHandler<SourceTimetableClientOptions>(nameof(SourceTimetableClient)));

services.AddHttpClient<LessonHookClient>(client => 
        ConfigureClient<LessonHookClientOptions>(client, nameof(LessonHookClient)))
    .ConfigurePrimaryHttpMessageHandler(() => 
        ConfigureHandler<LessonHookClientOptions>(nameof(LessonHookClient)));

services.AddHttpClient<TimeHookClient>(client => 
        ConfigureClient<TimeHookClientOptions>(client, nameof(TimeHookClient)))
    .ConfigurePrimaryHttpMessageHandler(() => 
        ConfigureHandler<TimeHookClientOptions>(nameof(TimeHookClient)));

builder.Services.AddOptions<CollectorOptions>().BindConfiguration("Collector", b => b.ErrorOnUnknownConfiguration = true);

builder.Logging.AddSimpleConsole(opt =>
{
    opt.IncludeScopes = true;
    opt.TimestampFormat = "HH:mm:ss ";
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
