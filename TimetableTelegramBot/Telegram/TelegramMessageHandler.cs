using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using TimetableTelegramBot.Action.Commands;

namespace TimetableTelegramBot.Telegram;

public class TelegramMessageHandler(
    ILogger<TelegramMessageHandler> logger, 
    TelegramUserNotifier notifier, 
    CommandActionExecutor cList) : IDisposable
{
    private TelegramBotClient? _botClient;
    
    public void SubscribeToMessages(TelegramBotClient botClient)
    {
        if (_botClient != null)
            throw new Exception("Already Subscribed");
        _botClient = botClient;
        _botClient.OnUpdate += OnUpdateAsync;
    }

    public async Task OnUpdateAsync(Update update)
    {
        try
        {
            logger.LogInformation("Received update {}", update.Type);
            switch (update.Type)
            {
                case UpdateType.Message:
                    await cList.ExecuteAsync(update);
                    break;
                case UpdateType.CallbackQuery:
                    await cList.ExecuteAsync(update);
                    break;
            }
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error while handling update");
            notifier.UnhandledException(e, new UnhandledExceptionEventArgs(e, false));
        }
    }
    
    public void Dispose()
    {
        if (_botClient != null) _botClient.OnUpdate += OnUpdateAsync;
    }
}