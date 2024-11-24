using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Telegram.Bot;

namespace TimetableTelegramBot.Action.Commands.About;

public class AboutCommandAction(ITelegramBotClient tg, IOptions<Messages> messages) : PlainTextCommandAction(tg)
{   
    public override async Task ExecuteAsync()
    {
        ReplyText.AppendJoin('\n', messages.Value.Commands.About.Message);
        await FlushAsync();
    }
}
