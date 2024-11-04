using System.Text;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using TimetableTelegramBot.Model;

namespace TimetableTelegramBot.Action.Commands;

public abstract class PlainTextCommandAction(ITelegramBotClient tg) : ICommandAction
{
    private Lazy<UserSettingsModel?> _lazyUserSettingsModel;
    
    protected StringBuilder ReplyText { get; } = new();
    protected ITelegramBotClient Client { get; } = tg;

    protected ParseMode ParseMode { get; set; } = ParseMode.Markdown;
    protected Message Message { get; private set; }
    protected UpdateType UpdateType { get; private set; }
    protected UserSettingsModel? UserSettings => _lazyUserSettingsModel.Value;

    public void Configure(Message message, UpdateType updateType, Lazy<UserSettingsModel?> userSettings)
    {
        Message = message;
        UpdateType = updateType;
        _lazyUserSettingsModel = userSettings;
    }
    
    public abstract Task ExecuteAsync();

    protected void Line(string? text = null) => ReplyText.AppendLine(text);
    protected void Lines(params string[] text) => ReplyText.AppendLine(string.Join(Environment.NewLine, text));

    protected async Task SendAsync(ChatId? chatId = null)
    {
        await Client.SendTextMessageAsync(chatId ?? Message.Chat.Id, ReplyText.ToString(), parseMode: ParseMode);
    }
    
    protected async Task SendResponseAsync()
    {
        await Client.SendTextMessageAsync(Message.Chat.Id, ReplyText.ToString(), replyParameters: new ReplyParameters
        {
            MessageId = Message.MessageId,
            AllowSendingWithoutReply = false
        }, parseMode: ParseMode);
    }
}