using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Types.ReplyMarkups;
using TimetableTelegramBot.Contexts;

namespace TimetableTelegramBot.Action.Commands.Subscribe;

public class SubscribeCommandAction(
    IOptions<SubscribeCommandMessages> messages,
    UserContext ctx,
    [FromKeyedServices($"{nameof(SubscribeCommandAction)}_command")] CommandInfo commandInfo,
    ITelegramBotClient tg
    ) : PlainTextCommandAction(tg)
{
    public override async Task ExecuteAsync()
    {
        if (UserSettings == null
            || UserSettings.EventFilter is null or { Length: <= 0 })
        {
            Line(messages.Value.FilterNotFound);
            _ = SendResponseAsync();
            return;
        }

        bool newValue = UserSettings.IsSubscribed;

        try
        {
            IDictionary<string, string> args = commandInfo.ParseArgumentsValues(Message.Text);
            if (args.TryGetValue("enable", out var value))
                bool.TryParse(value, out newValue);
        }
        catch (Exception e)
        {
           //ignored
        }
       
        if (newValue)
        {
            Line(messages.Value.SuccessfullySubscribed);
            Buttons.Add([InlineKeyboardButton.WithCallbackData(messages.Value.SubscribedButton, $"{commandInfo.Name} enable {!newValue}")]);
        }
        else
        {
            Line(messages.Value.SuccessfullyUnsubscribed);
            Buttons.Add([InlineKeyboardButton.WithCallbackData(messages.Value.UnsubscribedButton, $"{commandInfo.Name} enable {!newValue}")]);
        }

        if (newValue != UserSettings.IsSubscribed)
        {
            UserSettings.IsSubscribed = newValue;
            ctx.UserSettings.Update(UserSettings);
            await ctx.SaveChangesAsync();
        }
       
        _ = FlushAsync();
    }
}