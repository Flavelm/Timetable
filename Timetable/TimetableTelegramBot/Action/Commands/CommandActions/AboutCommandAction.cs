using Microsoft.Extensions.Options;
using Telegram.Bot;
using TimetableTelegramBot.Options;

namespace TimetableTelegramBot.Action.Commands.CommandActions;

public class AboutCommandAction(ITelegramBotClient tg, IOptions<Messages> messages) : PlainTextCommandAction(tg)
{   
    public override async Task ExecuteAsync()
    {
        ReplyText.AppendJoin('\n', messages.Value.Commands.About.Message);
        await FlushAsync();
    }
}
