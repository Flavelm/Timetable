using System.Text;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace TimetableTelegramBot.Commands;

public abstract class PlainTextCommandAction(ITelegramBotClient tg) : ICommandAction, IDisposable
{
    protected StringBuilder ReplyText { get; } = new();
    protected ITelegramBotClient Client { get; } = tg;

    protected ParseMode ParseMode { get; set; } = ParseMode.Markdown;
    public Message Message { get; protected set; }
    
    private bool _sent;

    ~PlainTextCommandAction()
    {
        ReleaseUnmanagedResources();
    }

    public abstract Task ExecuteAsync(Message message, UpdateType updateType);

    protected void Line(string? text = null) => ReplyText.AppendLine(text);
    protected void Lines(params string[] text) => ReplyText.AppendLine(string.Join(Environment.NewLine, text));

    protected async Task SendAsync(ChatId? chatId = null)
    {
        await Client.SendTextMessageAsync(chatId ?? Message.Chat.Id, ReplyText.ToString(), parseMode: ParseMode);
        _sent = true;
    }
    
    protected async Task SendResponseAsync()
    {
        await Client.SendTextMessageAsync(Message.Chat.Id, ReplyText.ToString(), replyParameters: new ReplyParameters
        {
            MessageId = Message.MessageId,
            AllowSendingWithoutReply = false
        }, parseMode: ParseMode);
        _sent = true;
    }

    private void ReleaseUnmanagedResources()
    {
        if (!_sent)
            _ = SendResponseAsync();
    }

    public void Dispose()
    {
        ReleaseUnmanagedResources();
        GC.SuppressFinalize(this);
    }
}