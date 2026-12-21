using Microsoft.Extensions.Options;
using Telegram.Bot;
using TimetableTelegramBot.Options;

namespace TimetableTelegramBot.Action.Commands.CommandActions;

public class PrivacyCommandAction(ITelegramBotClient tg, IOptions<Messages> messages) : PlainTextCommandAction(tg)
{   
    public override async Task ExecuteAsync()
    {
        Line("Everything is secret, even the privacy policy");
        await FlushAsync();
    }
}