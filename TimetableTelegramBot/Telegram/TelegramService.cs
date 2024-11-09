using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Types;
using TimetableTelegramBot.Action.Commands;

namespace TimetableTelegramBot.Telegram;

public class TelegramService(
    IServiceProvider serviceProvider,
    ILogger<TelegramService> logger,
    TelegramBotClientFactory factory,
    TelegramMessageHandler handler,
    IOptions<SecretOptions> options,
    TelegramTokenHolder tokenHolder,
    CommandList registry)
    : IHostedService
{
    
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var bot = factory.Create(cancellationToken);
        handler.SubscribeToMessages(bot);        
        var me = await bot.GetMeAsync(cancellationToken: cancellationToken);
        logger.LogInformation($"Hello, World! I am user {me.Id} and my name is {me.FirstName}.");
        
        List<BotCommand> commands = registry.Commands
            .Where(ci => ci.IsVisible)
            .Select(e => e.AsBotCommand)
            .ToList();
        
        await bot.SetMyCommandsAsync(commands, cancellationToken: cancellationToken);
        logger.LogInformation($"The commands ({string.Join(',', commands.Select(e => e.Command))}) were sent to telegram");

        if (options.Value is { Hook.Enabled: true, Hook.Endpoint: not null })
        {
            await bot.SetWebhookAsync(options.Value.Hook.Endpoint, secretToken: tokenHolder.Token);
            logger.LogInformation("Set hook {} to telegram", options.Value.Hook.Enabled);
        }
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        await serviceProvider.GetRequiredService<ITelegramBotClient>().CloseAsync(cancellationToken: cancellationToken);
    }
}