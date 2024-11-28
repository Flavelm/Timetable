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
    private Func<IEnumerable<IEnumerable<InlineKeyboardButton>>, IReplyMarkup> func;
    
    public override async Task ExecuteAsync()
    {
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
                ReplyText.AppendLine("Кнопки открыты");
                BtnCallback("Сегодня", string.Empty);
                BtnCallback("Завтра", string.Empty);
                func = inlineKeyboard =>
                    new ReplyKeyboardMarkup(inlineKeyboard.SelectMany(e 
                        => e.Select(s 
                            => new KeyboardButton(s.Text))))
                    {
                        ResizeKeyboard = true
                    };
                break;
            case false:
                ReplyText.AppendLine("Кнопки закрыты");
                func = _ => new ReplyKeyboardRemove();
                break;
            default:
                ReplyText.AppendLine("Отобразить кнопки?");
                BtnCallback("Открыть", commandInfo.ToText(args, ["enable", "true"]));
                BtnCallback("Закрыть", commandInfo.ToText(args, ["enable", "false"]));
                func = inlineKeyboard => new InlineKeyboardMarkup(inlineKeyboard);
                break;
        }

        await SendAsync();

        await Client.DeleteMessage(Message.Chat.Id, Message.Id);
    }

    protected override IReplyMarkup ReplyMarkup(IEnumerable<IEnumerable<InlineKeyboardButton>> inlineKeyboard)
        => func(inlineKeyboard);
}