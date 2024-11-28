using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using TimetableTelegramBot.Contexts;
using TimetableTelegramBot.Model;
using TimetableTelegramBot.Options;

namespace TimetableTelegramBot.Action.Commands.CommandActions;

public class StartCommandAction(
    ITelegramBotClient tg,
    UserContext context,
    [FromKeyedServices($"{nameof(StartCommandAction)}_command")] CommandInfo commandInfo,
    IOptions<Messages> messages) : PlainTextCommandAction(tg, commandInfo)
{   
    public override async Task ExecuteAsync()
    {
        ReplyText.AppendJoin('\n', messages.Value.Commands.Start.Welcome);
        
        if (Message.From != null)
        {
            ProfileModel? profileModel = 
                await context.Profile
                .FirstOrDefaultAsync(e =>
                    e.Type == ProfileType.Telegram
                    && ((TelegramProfileModel)e).ProfileId == Message.From.Id);
            if (profileModel is null)
            {
                await context.AddAsync(Message.From.ToProfile());
                await context.SaveChangesAsync();
            }
        }
        
        await FlushAsync();
    }
}