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
using Telegram.Bot;
using TimetableHookApi;
using TimetableTelegramBot;
using TimetableTelegramBot.Action.Commands;
using TimetableTelegramBot.Action.Commands.About;
using TimetableTelegramBot.Action.Commands.Filter;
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

void ConfigureLogger(ILoggingBuilder builder)
{
    builder.AddSimpleConsole(opt =>
    {
        opt.IncludeScopes = true;
        opt.TimestampFormat = "HH:mm:ss ";
    });
    builder.SetMinimumLevel(LogLevel.Trace);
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

services.AddControllers()
    .AddJsonOptions(opt => JsonBotAPI.Configure(opt.JsonSerializerOptions));

services.AddEndpointsApiExplorer();
services.AddSwaggerGen();

Dictionary<ICommandInfo, Type> commands = new()
{
    { new AboutCommandInfo(),     typeof(AboutCommandAction)     },
    { new StartCommandInfo(),     typeof(StartCommandAction)     },
    { new FilterCommandInfo(),    typeof(FilterCommandAction)    },
    { new PrivacyCommandInfo(),   typeof(PrivacyCommandAction)   },
    { new SubscribeCommandInfo(), typeof(SubscribeCommandAction) },
    { new TimetableCommandInfo(), typeof(TimetableCommandAction) }
};

foreach (var command in commands)
{
    var cmd = command.Key.Name;
    var action = $"{command.Key.Name}_command_action";
    logger.LogInformation($"Adding command {cmd} with action {action}");
    services.AddKeyedScoped(typeof(ICommandAction), action, command.Value);
    services.AddSingleton(command.Key.GetType());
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

registry.AddCommands(commands
    .Select(e => e.Key)
    .ToArray()
);

app.MapControllers();

app.Run();