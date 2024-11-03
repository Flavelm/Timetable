using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using TimetableTelegramBot.Telegram;

namespace TimetableTelegramBot.Commands.Start;

public class StartCommandAction(ITelegramBotClient tg, IOptions<Messages> messages) : PlainTextCommandAction(tg)
{   
    public override async Task ExecuteAsync(Message message, UpdateType updateType)
    {
        Message = message;
        ReplyText.AppendJoin('\n', messages.Value.Commands.Start.Welcome);
        await SendResponseAsync();
    }
}