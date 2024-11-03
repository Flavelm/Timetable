using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace TimetableTelegramBot.Commands.About;

public class AboutCommandAction(ITelegramBotClient tg, IOptions<Messages> messages) : PlainTextCommandAction(tg)
{   
    public override async Task ExecuteAsync(Message message, UpdateType updateType)
    {
        Message = message;
        ReplyText.AppendJoin('\n', messages.Value.Commands.About.Message);
        ParseMode = ParseMode.Markdown;
        await SendResponseAsync();
    }
}