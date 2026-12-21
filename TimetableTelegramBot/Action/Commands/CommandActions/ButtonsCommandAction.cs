using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Types.ReplyMarkups;
using TimetableTelegramBot.Options;

namespace TimetableTelegramBot.Action.Commands.CommandActions;

public class ButtonsCommandAction(
    ILogger<ButtonsCommandAction> logger,
    IOptions<Messages> messages,
    ITelegramBotClient client,
    [FromKeyedServices($"{nameof(ButtonsCommandAction)}_command")] CommandInfo commandInfo
    ) : PlainTextCommandAction(client)
{
    private Func<IEnumerable<IEnumerable<InlineKeyboardButton>>, IReplyMarkup> func = _ => null;
    
    public override async Task ExecuteAsync()
    {
        if (Message.Chat is null || Message.From is null)
        {
            return;
        }
        
        if (Message.From.Id != Message.Chat.Id)
        {
            Line(messages.Value.Commands.Buttons.GroupPolicy);
            await FlushAsync();
            return;
        }
        
        IDictionary<string, string> args;
        try
        {
            args = commandInfo.ParseArgumentsValues(Message.Text);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Failed to parse arguments in {}", Message.Text);
            Line(messages.Value.IncorrectArguments);
            _ = FlushAsync();
            return;
        }

        bool? enable = null;
        if (args.TryGetValue("enable", out var enableStr))
            if (bool.TryParse(enableStr, out var enable0))
                enable = enable0;
        
        switch (enable)
        {
            case true:
                ReplyText.AppendLine(messages.Value.Commands.Buttons.SuccessfullyOpened);
                BtnCallback(messages.Value.Commands.Buttons.Button.Today, string.Empty);
                BtnCallback(messages.Value.Commands.Buttons.Button.Tomorrow, string.Empty);
                func = inlineKeyboard =>
                    new ReplyKeyboardMarkup(inlineKeyboard.SelectMany(e 
                        => e.Select(s 
                            => new KeyboardButton(s.Text))))
                    {
                        ResizeKeyboard = true
                    };
                break;
            case false:
                ReplyText.AppendLine(messages.Value.Commands.Buttons.SuccessfullyClosed);
                func = _ => new ReplyKeyboardRemove();
                break;
            default:
                ReplyText.AppendLine(messages.Value.Commands.Buttons.Question);
                BtnCallback("Открыть", commandInfo.ToText(args, ["enable", "true"]));
                BtnCallback("Закрыть", commandInfo.ToText(args, ["enable", "false"]));
                func = inlineKeyboard => new InlineKeyboardMarkup(inlineKeyboard);
                break;
        }

        await SendAsync();

        try
        {
            if (Message.Chat is {})
                await Client.DeleteMessage(Message.Chat.Id, Message.Id);
        }
        catch { /* IGNORED */ }
    }

    protected override IReplyMarkup ReplyMarkup(IEnumerable<IEnumerable<InlineKeyboardButton>> inlineKeyboard)
        => func(inlineKeyboard);
}