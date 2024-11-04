using Microsoft.Extensions.Options;
using Telegram.Bot;

namespace TimetableTelegramBot.Action.Commands.Start;

public class StartCommandAction(ITelegramBotClient tg, IOptions<Messages> messages) : PlainTextCommandAction(tg)
{   
    public override async Task ExecuteAsync()
    {
        ReplyText.AppendJoin('\n', messages.Value.Commands.Start.Welcome);
        await SendResponseAsync();
    }
}