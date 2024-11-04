using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using TimetableTelegramBot.Action.Commands;

namespace TimetableTelegramBot.Telegram;

public class TelegramMessageHandler(CommandRegistry registry) : IDisposable
{
    private TelegramBotClient? _botClient;
    
    public void SubscribeToMessages(TelegramBotClient botClient)
    {
        if (_botClient != null)
            throw new Exception("Already Subscribed");
        _botClient = botClient;
        _botClient.OnMessage += OnCommand;
    }

    private async Task OnCommand(Message message, UpdateType type)
    {
       _ = registry.Execute(message, type);
    }

    public void Dispose()
    {
        if (_botClient != null) _botClient.OnMessage -= OnCommand;
    }
}