using System.Text;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using TimetableTelegramBot.Model;

namespace TimetableTelegramBot.Action.Commands;

public abstract class PlainTextCommandAction(ITelegramBotClient tg) : ICommandAction
{
    private List<List<InlineKeyboardButton>>? _lazyButtons;
    private Lazy<UserSettingsModel?> _lazyUserSettingsModel;
    
    protected StringBuilder ReplyText { get; } = new();
    protected ITelegramBotClient Client { get; } = tg;

    protected ParseMode ParseMode { get; set; } = ParseMode.Html;
    protected CommandMessage Message { get; private set; }
    protected List<List<InlineKeyboardButton>> Buttons => _lazyButtons ??= new List<List<InlineKeyboardButton>>();
    protected UserSettingsModel? UserSettings => _lazyUserSettingsModel.Value;

    public void Configure(CommandMessage update, Lazy<UserSettingsModel?> userSettings)
    {
        Message = update;
        _lazyUserSettingsModel = userSettings;
    }
    
    public abstract Task ExecuteAsync();
    
    protected void Line(string? text = null) => ReplyText.AppendLine(text);
    protected void Lines(params string[] text) => ReplyText.AppendLine(string.Join(Environment.NewLine, text));
    
    protected void NextButtonRow() => Buttons.Add([]);

    protected void BtnCallback(string text, string callbackData, bool newLine = false)
    {
        if (Buttons.Count == 0)
            NextButtonRow();
        if (Buttons.Count != 1 && newLine) 
            NextButtonRow();
        Buttons[^1].Add(InlineKeyboardButton.WithCallbackData(text, callbackData));
    }

    protected async Task FlushAsync()
    {
        if (Message.SourceType == UpdateType.CallbackQuery)
            _ = EditAsync();
        else 
            _ = SendAsync();
    }

    protected async Task SendAsync(ChatId? chatId = null)
    {
        await Client.SendTextMessageAsync(
            chatId ?? Message.Chat.Id,
            ReplyText.ToString(),
            replyMarkup: new InlineKeyboardMarkup(Buttons),
            parseMode: ParseMode);
    }
    
    protected async Task SendResponseAsync()
    {
        await Client.SendTextMessageAsync(Message.Chat.Id, ReplyText.ToString(), replyParameters: new ReplyParameters
        {
            MessageId = Message.Id,
            AllowSendingWithoutReply = false
        }, 
            parseMode: ParseMode,
            replyMarkup: new InlineKeyboardMarkup(Buttons));
    }
    
    protected async Task EditAsync()
    {
        await Client.EditMessageTextAsync(
            Message.Chat.Id,
            Message.Id, 
            ReplyText.ToString(), 
            parseMode: ParseMode,
            replyMarkup: new InlineKeyboardMarkup(Buttons));
    }
}