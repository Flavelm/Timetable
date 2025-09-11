using System.Text;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using TimetableTelegramBot.Model;
using TimetableTelegramBot.Services;

namespace TimetableTelegramBot.Action.Commands;

public abstract class PlainTextCommandAction(
    ITelegramBotClient tg,
    CommandInfo? commandInfo = null
    ) : ICommandAction
{
    private List<List<InlineKeyboardButton>>? _lazyButtons;
    private Lazy<UserSettingsModel?> _lazyUserSettingsModel;
    private ILogger _logger;
    private IExceptionReport _report;

    protected StringBuilder ReplyText { get; } = new();
    protected ITelegramBotClient Client { get; } = tg;
    protected CommandInfo? CommandInfo { get; } = commandInfo;

    protected LinkPreviewOptions LinkPreviewOptions { get; } = new() { IsDisabled = true };
    protected ParseMode ParseMode { get; set; } = ParseMode.Html;
    protected CommandMessage Message { get; private set; }
    protected List<List<InlineKeyboardButton>> Buttons => _lazyButtons ??= new List<List<InlineKeyboardButton>>();
    protected UserSettingsModel? UserSettings => _lazyUserSettingsModel.Value;

    public void Configure(CommandMessage update, Lazy<UserSettingsModel?> userSettings, ILogger logger, IExceptionReport report)
    {
        Message = update;
        _lazyUserSettingsModel = userSettings;
        if (logger == null && report == null)
            throw new ArgumentException();
        _logger = logger;
        _report = report;
    }

    private void AppendStaticButtons()
    {
        if (CommandInfo is null or { StaticButtons: null })
            return;
        
        foreach (var staticButtonRow in CommandInfo.StaticButtons)
        {
            NextButtonRow();
            foreach (var staticButton in staticButtonRow)
            {
                AppendButton(staticButton);
            }
        }
    }
    
    public abstract Task ExecuteAsync();

    protected virtual IReplyMarkup ReplyMarkup(IEnumerable<IEnumerable<InlineKeyboardButton>> inlineKeyboard) => new InlineKeyboardMarkup(inlineKeyboard);
    
    protected void AppendButton(CommandActionButton actionForButton)
    {
        string line = new CommandInfo
        {
            Symbol = actionForButton.Symbol,
            Name = actionForButton.Command
        }.ToText(actionForButton.Arguments);
        BtnCallback(actionForButton.DisplayText, line);
    }
    
    protected void Line(string? text = null) => ReplyText.AppendLine(text);
    protected void Lines(params string[] text) => ReplyText.AppendLine(string.Join(Environment.NewLine, text));

    protected void NextButtonRow()
    {
        switch (Buttons.Count)
        {
            case 0:
                Buttons.Add([]);
                break;
            case > 0:
                if (Buttons[^1].Count != 0)
                    Buttons.Add([]);
                break;
        }
    }

    protected void BtnCallback(string text, string callbackData, bool newLine = false)
    {
        if (Buttons.Count == 0)
            NextButtonRow();
        if (newLine) 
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
        AppendStaticButtons();
        try
        {
            await Client.SendMessage(
                chatId ?? Message.Chat.Id,
                ReplyText.ToString(),
                replyMarkup: ReplyMarkup(Buttons),
                parseMode: ParseMode,
                linkPreviewOptions: LinkPreviewOptions);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Error while SendAsync. Payload: {}", ReplyText.ToString());
            await _report.Report(exception);
        }
    }
    
    protected async Task SendResponseAsync()
    {
        AppendStaticButtons();
        try
        {
            await Client.SendMessage(Message.Chat.Id, ReplyText.ToString(), replyParameters: new ReplyParameters
            {
                MessageId = Message.Id,
                AllowSendingWithoutReply = false
            }, 
                parseMode: ParseMode,
                replyMarkup: ReplyMarkup(Buttons),
                linkPreviewOptions: LinkPreviewOptions);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Error while SendResponseAsync. Payload: {}", ReplyText.ToString());
            await _report.Report(exception);
        }
    }
    
    protected async Task EditAsync()
    {
        try
        {
            AppendStaticButtons();
            await Client.EditMessageText(
                Message.Chat.Id,
                Message.Id, 
                ReplyText.ToString(), 
                parseMode: ParseMode,
                replyMarkup: new InlineKeyboardMarkup(Buttons),
                linkPreviewOptions: LinkPreviewOptions);
        }
        catch (Exception exception)
        {
            if (exception is ApiRequestException apiRequestException
                && apiRequestException.Message.Contains("specified new message content and reply markup are exactly the same as a current content and reply markup of the message")
                && Message.QueryId != null)
            {
                await Client.AnswerCallbackQuery(Message.QueryId, text: "Ничего не поменялось, либо...");
                return;
            }
            
            _logger.LogError(exception, "Error while EditAsync. Payload: {}", ReplyText.ToString());
            await _report.Report(exception);
        }
    }
}