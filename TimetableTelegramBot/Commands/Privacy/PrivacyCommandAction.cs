using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace TimetableTelegramBot.Commands.Privacy;

public class PrivacyCommandAction(ITelegramBotClient tg, IOptions<Messages> messages) : PlainTextCommandAction(tg)
{   
    public override async Task ExecuteAsync(Message message, UpdateType updateType)
    {
        Message = message;
        Line("Everything is secret, even the privacy policy");
        await SendResponseAsync();
    }
}