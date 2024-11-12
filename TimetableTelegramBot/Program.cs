using System.Collections.ObjectModel;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using TimetableHookApi;
using TimetableTelegramBot;
using TimetableTelegramBot.Action.Commands;
using TimetableTelegramBot.Action.Commands.About;
using TimetableTelegramBot.Action.Commands.Filter;
using TimetableTelegramBot.Action.Commands.NewFilter;
using TimetableTelegramBot.Action.Commands.Privacy;
using TimetableTelegramBot.Action.Commands.Start;
using TimetableTelegramBot.Action.Commands.Subscribe;
using TimetableTelegramBot.Action.Commands.Timetable;
using TimetableTelegramBot.Backend;
using TimetableTelegramBot.Client;
using TimetableTelegramBot.Contexts;
using TimetableTelegramBot.Telegram;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile("appsettings.json")
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddJsonFile("appsettings.secrets.json")
    .AddEnvironmentVariables();

var services = builder.Services;

void ConfigureLogger(ILoggingBuilder loggingBuilder)
{
    /*if (builder.Environment.IsProduction())
    {
        loggingBuilder.AddSystemdConsole(opt =>
        {
            opt.IncludeScopes = true;
        });
        return;
    }*/
    loggingBuilder.AddSimpleConsole(opt =>
    {
        opt.IncludeScopes = true;
        opt.TimestampFormat = "HH:mm:ss ";
    });
}

using var loggerFactory = LoggerFactory.Create(ConfigureLogger);

ILogger<Program> logger = loggerFactory.CreateLogger<Program>();

services.AddLogging(ConfigureLogger);

services.AddDbContext<UserContext>(opt =>
{
    if (builder.Environment.IsDevelopment())
        opt.UseSqlite(builder.Configuration.GetConnectionString("Sqlite"));
    if (builder.Environment.IsProduction())
        opt.UseMySql(
            builder.Configuration.GetConnectionString("MariaDb"),
            new MariaDbServerVersion(new Version(10, 5, 4))
        );
});

services
    .AddSingleton<TelegramMessageHandler>()
    .AddSingleton<TelegramTokenHolder>()
    .AddTransient<TelegramUserNotifier>()
    .AddSingleton<CommandList>()
    .AddSingleton<TelegramBotClientFactory>()
    .AddSingleton<IBackendResponseCache, BackendCacheRefresher>()
    .AddHostedService<BackendCacheRefresher>(sp => (BackendCacheRefresher)sp.GetRequiredService<IBackendResponseCache>())
    .AddSingleton<BackendCacheRefresher>(sp => (BackendCacheRefresher)sp.GetRequiredService<IBackendResponseCache>())
    .AddSingleton<ITelegramBotClient>(sp => sp.GetRequiredService<TelegramBotClientFactory>().Create())
    .AddHostedService<TelegramService>();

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
services.AddOptions<Messages>().BindConfiguration("Messages");

services.AddOptions<TimetableCommandMessages>().BindConfiguration("Messages:Commands:Timetable");
services.AddOptions<SubscribeCommandMessages>().BindConfiguration("Messages:Commands:Subscribe");
services.AddOptions<FilterCommandMessages>().BindConfiguration("Messages:Commands:Filter");

services.AddControllers()
    .AddJsonOptions(opt => JsonBotAPI.Configure(opt.JsonSerializerOptions));

services.AddEndpointsApiExplorer();
services.AddSwaggerGen();

ReadOnlyCollection<Type> actions =
new List<Type>
{
    typeof(AboutCommandAction),
    typeof(StartCommandAction),
    typeof(FilterCommandAction),
    typeof(PrivacyCommandAction),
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

services.AddHttpClient<BackendClient>(opt =>
{
    opt.BaseAddress = new Uri(builder.Configuration["Secret:Backend"]);
    opt.DefaultRequestHeaders.Add("ApiKey", builder.Configuration["Secret:BackendSecret"]);
});

var app = builder.Build();

AppDomain.CurrentDomain.UnhandledException += app.Services.GetRequiredService<TelegramUserNotifier>().UnhandledException;
    
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.Logger.LogInformation($"Application started at: {DateTime.Now}");

var sp = app.Services;

var registry = sp.GetRequiredService<CommandList>();

registry.AddCommands(commandInfos.ToArray());

app.MapControllers();

app.Run();