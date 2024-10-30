using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using TimetableTelegramBot.Telegram;

namespace TimetableTelegramBot.Commands.Subscribe;

public class SubscribeCommandAction(TgBotHolder tg) : ICommandAction
{
    public Type CommandInfo => typeof(SubscribeCommandInfo);
    
    public async Task ExecuteAsync(Message message, UpdateType updateType)
    {
        await tg.Client.SendTextMessageAsync(message.Chat, $"Hello, {message.From.Id}!");
    }
}