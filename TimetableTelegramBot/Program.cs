using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using TimetableTelegramBot;
using TimetableTelegramBot.Action.Commands;
using TimetableTelegramBot.Action.Commands.CommandActions;
using TimetableTelegramBot.Client;
using TimetableTelegramBot.Contexts;
using TimetableTelegramBot.Model.Timetable;
using TimetableTelegramBot.Options;
using TimetableTelegramBot.Services;
using TimetableTelegramBot.Services.MessageBuilder;
using TimetableTelegramBot.Telegram;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile("appsettings.json")
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddJsonFile("appsettings.secrets.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

void SetCulture(string? culture)
{
    if (culture is null) 
        return;
    CultureInfo cultureInfo = CultureInfo.GetCultureInfo(culture);
    CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
    CultureInfo.CurrentCulture = cultureInfo;
}

SetCulture(builder.Configuration["Culture"]);

var services = builder.Services;

void ConfigureLogger(ILoggingBuilder loggingBuilder)
{
    loggingBuilder.AddSimpleConsole(opt =>
    {
        opt.IncludeScopes = true;
        opt.TimestampFormat = "HH:mm:ss ";
    });
}

using var loggerFactory = LoggerFactory.Create(ConfigureLogger);

ILogger<Program> logger = loggerFactory.CreateLogger<Program>();

//services.AddLogging(ConfigureLogger);

services.AddDbContext<UserContext>(opt =>
{
    opt.UseNpgsql(builder.Configuration.GetConnectionString("Npgsql"));
});

services.AddDbContext<LessonContext>(opt =>
{
    opt.UseNpgsql(builder.Configuration.GetConnectionString("Npgsql"));
    if (builder.Environment.IsDevelopment())
        opt.EnableSensitiveDataLogging();
});

/*if (builder.Configuration.GetConnectionString("Redis") is {} conStr)
    services.AddStackExchangeRedisCache(opt => opt.Configuration = conStr);
else
    services.AddDistributedMemoryCache();*/

services.AddTransient<LessonMessageBuilder>()
        .AddTransient<ModelFormatter>();

services.AddTransient<IExceptionReport, TelegramUserNotifier>(sp => sp.GetRequiredService<TelegramUserNotifier>())
        .AddSingleton<ILessonCache, BackendCache>()
        .AddSingleton<ITimetableCache>(sp => (ITimetableCache)sp.GetRequiredService<ILessonCache>())
        .AddSingleton<ILessonTimeService, LessonTimeService>(sp =>
            new LessonTimeService(
                sp.GetRequiredService<IOptionsMonitor<TimeModelOptions>>(),
                sp.GetRequiredService<IConfiguration>().GetSection("UseJavaScriptEngine").Get<bool>() is true 
                    ? sp.GetRequiredService<NetworkLessonTimeService>() 
                    : null,
                sp.GetRequiredService<IExceptionReport>()
            )
        )
        .AddSingleton<TimetableDownloader>()
        .AddHostedService<TimetableDownloader>(sp => sp.GetRequiredService<TimetableDownloader>());

if (builder.Configuration.GetSection("UseJavaScriptEngine").Get<bool>() is true)
{
    services.AddSingleton<NetworkLessonTimeService>()
        .AddHostedService<NetworkLessonTimeService>(sp => sp.GetRequiredService<NetworkLessonTimeService>());
}

services.AddTransient<TelegramUserNotifier>()
        .AddSingleton<TelegramMessageHandler>()
        .AddSingleton<TelegramTokenHolder>()
        .AddSingleton<TelegramBotClientFactory>()
        .AddSingleton<CommandActionExecutor>()
        .AddSingleton<ITelegramBotClient>(sp => sp.GetRequiredService<TelegramBotClientFactory>().Create())
        .AddHostedService<TelegramService>();

services.AddHttpClient<BackendClient>(opt =>
{
    opt.BaseAddress = new Uri(builder.Configuration["Secret:Backend"]);
    opt.DefaultRequestHeaders.Add("ApiKey", builder.Configuration["Secret:BackendSecret"]);
});

services.AddHttpClient<TimetableClient>(opt =>
{
    opt.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("TimetableBot", "0.1"));
}).ConfigurePrimaryHttpMessageHandler(opt =>
{
    TimetableClientOptions? options = opt.GetRequiredService<IOptions<SecretOptions>>().Value.TimetableClientOptions;
    WebProxy? proxy = null;
    if (options is { Proxy: not null })
        proxy = new WebProxy(new Uri(options.Proxy));
    else 
        logger.LogWarning("Proxy for timetable not set");
    if (proxy is { Address.UserInfo.Length: > 0 })
    {
        var auth = proxy.Address.UserInfo.Split(":");
        proxy.Credentials = new NetworkCredential(auth[0], auth[1]);
    }
    return new HttpClientHandler
    {
        UseProxy = proxy is { },
        Proxy = proxy
    };
});

services.AddAuthentication()
    .AddScheme<ApiKeyAuthenticationOptions, ApiKeyAuthenticationHandler>("ApiKey", 
        opt => opt.ApiKey = builder.Configuration["Secret:ApiKey"]);

services.AddAuthorization(opt =>
{
    opt.AddPolicy("ApiToken",
        policy =>
            policy.AddAuthenticationSchemes("ApiKey")
                .RequireAuthenticatedUser());
});

services.AddOptions<SecretOptions>().BindConfiguration("Secret");
services.AddOptions<List<CommandTemplate>>().BindConfiguration("CommandTemplates");
services.AddOptions<Messages>().BindConfiguration("Messages");
services.AddOptions<TimeModelOptions>().BindConfiguration("Model:Time");
services.AddOptions<FormatOptions>().BindConfiguration("Model:Format");

services.AddOptions<TimetableCommandMessages>().BindConfiguration("Messages:Commands:Timetable");
services.AddOptions<SubscribeCommandMessages>().BindConfiguration("Messages:Commands:Subscribe");
services.AddOptions<NewFilterCommandMessages>().BindConfiguration("Messages:Commands:NewFilter");
services.AddOptions<FilterCommandMessages>().BindConfiguration("Messages:Commands:Filter");

services.AddControllers()
    .AddJsonOptions(opt => JsonBotAPI.Configure(opt.JsonSerializerOptions));

services.AddEndpointsApiExplorer();
services.AddSwaggerGen();

ReadOnlyCollection<Type> actions = new List<Type>
{
    typeof(AboutCommandAction),
    typeof(StartCommandAction),
    typeof(FilterCommandAction),
    typeof(PrivacyCommandAction),
    typeof(ButtonsCommandAction),
    typeof(NewFilterCommandAction),
    typeof(SubscribeCommandAction),
    typeof(TimetableCommandAction)
}.AsReadOnly();

ReadOnlyCollection<CommandInfo> commandInfos = (builder.Configuration
    .GetSection("Commands")
    .Get<List<CommandInfo>>() ?? [])
    .AsReadOnly();

if (commandInfos.Count == 0)
    logger.LogWarning("No commands found!");

CommandInfo? FindCommandInfoByServiceKey(string key)
{
    string[] split = key.Split("_");
    string actionName = split[0];
    return commandInfos.FirstOrDefault(ci => ci.Action.StartsWith(actionName));
}

foreach (var command in commandInfos)
{
    Type? actionType = actions.FirstOrDefault(actionType => actionType.Name == command.Action);
    if (actionType is null)
        throw new Exception($"Action {command.Action} not found");
    
    string commandInfoKey = $"{actionType.Name}_command";
    services.AddKeyedTransient<CommandInfo>(commandInfoKey,
        (_, key) => (key is string keyStr
            ? FindCommandInfoByServiceKey(keyStr)
            : throw new ArgumentException("Invalid key for request"))
                    ?? throw new InvalidOperationException("Action not found"));
    
    string actionKey = $"{actionType.Name}_command_action";
    services.AddKeyedScoped(typeof(ICommandAction), actionKey, actionType);
    
    logger.LogInformation($"Added command {commandInfoKey} with action {actionKey}");
}

logger.LogInformation($"Build finished at: {DateTime.Now}");

var app = builder.Build();

var notifier = app.Services.GetRequiredService<TelegramUserNotifier>();
AppDomain.CurrentDomain.UnhandledException += notifier.UnhandledException;
    
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

var sp = app.Services;

using (var scope = sp.CreateScope())
{
    var scopeSp = scope.ServiceProvider;
    await using var userCtx = scopeSp.GetRequiredService<UserContext>();
    try
    {
        userCtx.Database.Migrate();
    }
    catch (Exception e)
    {
        logger.LogInformation(e, "{} is already migrated", nameof(UserContext));
    }

    await using var lessonCtx = scopeSp.GetRequiredService<LessonContext>();
    try
    {
        lessonCtx.Database.Migrate();
    }
    catch (Exception e)
    {
        logger.LogInformation(e, "{} is already migrated", nameof(LessonContext));
    }
  

    var lessonCache = scopeSp.GetRequiredService<ILessonCache>();
    await lessonCache.RefreshCacheIfNeeded();
}

var registry = sp.GetRequiredService<CommandActionExecutor>();
registry.AddCommands(commandInfos.ToArray());

app.MapControllers();

logger.LogInformation($"Application started at: {DateTime.Now}");

app.Run();