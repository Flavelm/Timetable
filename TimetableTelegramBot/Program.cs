using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;
using TimetableHookApi;
using TimetableTelegramBot;
using TimetableTelegramBot.Backend;
using TimetableTelegramBot.Client;
using TimetableTelegramBot.Commands;
using TimetableTelegramBot.Commands.Subscribe;
using TimetableTelegramBot.Commands.Timetable;
using TimetableTelegramBot.Telegram;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile("appsettings.json")
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
    .AddJsonFile("appsettings.secrets.json")
    .AddEnvironmentVariables();

var services = builder.Services;

Action<SimpleConsoleFormatterOptions> loggerOptions = opt =>
{
    opt.IncludeScopes = true;
    opt.TimestampFormat = "HH:mm:ss ";
};

using var loggerFactory = LoggerFactory.Create(loggingBuilder => loggingBuilder
    .SetMinimumLevel(LogLevel.Trace)
    .AddSimpleConsole(loggerOptions));

ILogger<Program> logger = loggerFactory.CreateLogger<Program>();

services.AddLogging(e =>
{
    e.AddSimpleConsole(loggerOptions);
    e.SetMinimumLevel(LogLevel.Trace);
});

services
    .AddTransient<TelegramMessageHandler>()
    .AddSingleton<CommandRegistry>()
    .AddSingleton<TelegramBotClientFactory>()
    .AddSingleton<TgBotHolder>(sp => new TgBotHolder { Client = sp.GetRequiredService<TelegramBotClientFactory>().Create() })
    .AddHostedService<BackendCacheRefresher>()
    .AddSingleton<IBackendResponseCache, BackendCacheRefresher>(sp => sp.GetRequiredService<BackendCacheRefresher>())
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

services.AddControllers();

services.AddEndpointsApiExplorer();
services.AddSwaggerGen();

List<KeyValuePair<ICommandInfo, Type>> commands = [
    new(new SubscribeCommandInfo(), typeof(SubscribeCommandAction)),
    new(new TimetableCommandInfo(), typeof(TimetableCommandAction))
];

foreach (var command in commands)
{
    logger.LogInformation($"Adding command {command.Key.Name} with action {command.Value.Name}");
    services.AddKeyedScoped(typeof(ICommandAction), $"{command.Key.Name}_action", command.Value);
    services.AddSingleton(command.Key);
}

services.AddHttpClient<BackendClient>(opt => opt.BaseAddress = new Uri("https://api.timetable.io"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.Logger.LogInformation($"Application started at: {DateTime.Now}");

var sp = app.Services;

var registry = sp.GetRequiredService<CommandRegistry>();

registry.AddCommands(commands.Select(e => e.Key).ToArray());

app.MapControllers();

app.Run();