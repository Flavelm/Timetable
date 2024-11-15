using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Telegram.Bot;

namespace TimetableTelegramBot.Action.Commands.NewFilter;

public class NewFilterCommandAction(
    ILogger<NewFilterCommandAction> logger,
    IOptions<Messages> messages,
    CommandInfo commandInfo,
    ITelegramBotClient tg
    ) : PlainTextCommandAction(tg)
{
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
            _ = SendResponseAsync();
            return;
        }


        ReplyText.AppendLine("Found args:");
        ReplyText.AppendJoin(' ', args.Select(e => e));
        await SendResponseAsync();
    }
}