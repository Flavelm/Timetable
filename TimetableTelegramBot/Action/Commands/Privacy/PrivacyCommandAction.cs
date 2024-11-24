using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Telegram.Bot;

namespace TimetableTelegramBot.Action.Commands.Privacy;

public class PrivacyCommandAction(ITelegramBotClient tg, IOptions<Messages> messages) : PlainTextCommandAction(tg)
{   
    public override async Task ExecuteAsync()
    {
        Line("Everything is secret, even the privacy policy");
        await FlushAsync();
    }
}