using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using TimetableTelegramBot.Action.Commands;
using TimetableTelegramBot.Options;

namespace TimetableTelegramBot.Telegram;

public class TelegramService(
    IServiceProvider serviceProvider,
    ILogger<TelegramService> logger,
    TelegramBotClientFactory factory,
    TelegramMessageHandler handler,
    IOptions<SecretOptions> options,
    TelegramTokenHolder tokenHolder,
    CommandActionExecutor registry)
    : IHostedService
{
    
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var bot = factory.Create(cancellationToken);
        
        if (options.Value is { Hook.Enabled: true, Hook.Endpoint: not null })
        {
            logger.LogInformation("Staring in hook mode");
            await bot.SetWebhook(
                options.Value.Hook.Endpoint, 
                allowedUpdates: [UpdateType.Message, UpdateType.CallbackQuery],
                secretToken: tokenHolder.Token,
                cancellationToken: cancellationToken);
            logger.LogInformation("Set hook {} to telegram", options.Value.Hook.Enabled);
        }
        else
        {
            logger.LogInformation("Staring in long polling mode");
            await bot.DeleteWebhook(cancellationToken: cancellationToken);
            handler.SubscribeToMessages(bot);
        }
        
        var me = await bot.GetMe(cancellationToken: cancellationToken);
        logger.LogInformation($"Hello, World! I am user {me.Id} and my name is {me.FirstName}.");
        
        List<BotCommand> commands = registry.Commands
            .Where(ci => ci.IsVisible)
            .Select(e => e.AsBotCommand)
            .ToList();
        
        await bot.SetMyCommands(commands, cancellationToken: cancellationToken);
        logger.LogInformation($"The commands ({string.Join(',', commands.Select(e => e.Command))}) were sent to telegram");
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        await serviceProvider.GetRequiredService<ITelegramBotClient>().Close(cancellationToken: cancellationToken);
    }
}