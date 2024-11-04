using Microsoft.Extensions.Options;
using Telegram.Bot;
using TimetableTelegramBot.Contexts;

namespace TimetableTelegramBot.Action.Commands.Subscribe;

public class SubscribeCommandAction(
    IOptions<Messages> messages,
    UserContext ctx,
    ITelegramBotClient tg
    ) : PlainTextCommandAction(tg)
{
    public override async Task ExecuteAsync()
    {
        if (UserSettings == null
            || UserSettings.EventFilter is null or { Length: <= 0 })
        {
            Line(messages.Value.Commands.Subscribe.FilterNotFound);
            _ = SendResponseAsync();
            return;
        }

        UserSettings.IsSubscribed = true; //TODO Unsubscribe
        ctx.UserSettings.Update(UserSettings);
        Line(messages.Value.Commands.Subscribe.Successfully);
        
        _ = SendResponseAsync();
    }
}