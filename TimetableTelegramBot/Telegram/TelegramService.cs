using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Types;
using TimetableTelegramBot.Action.Commands;

namespace TimetableTelegramBot.Telegram;

public class TelegramService(
    IServiceProvider serviceProvider,
    ILogger<TelegramService> logger,
    TelegramBotClientFactory factory,
    TelegramMessageHandler handler,
    CommandRegistry registry)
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
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        await serviceProvider.GetRequiredService<ITelegramBotClient>().CloseAsync(cancellationToken: cancellationToken);
    }
}