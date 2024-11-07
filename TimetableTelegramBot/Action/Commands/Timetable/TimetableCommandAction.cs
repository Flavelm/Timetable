using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using TimetableTelegramBot.Backend;
using TimetableTelegramBot.MessageBuilder;

namespace TimetableTelegramBot.Action.Commands.Timetable;

public class TimetableCommandAction(
    ITelegramBotClient tg, 
    IOptions<Messages> messages,
    IBackendResponseCache cache,
    TimetableCommandInfo commandInfo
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

        DateOnly dateNow = DateOnly.FromDateTime(DateTime.Now);
        
        int dayOfWeek = -1;
        if (Message.Text is {  } text)
        {
            var parsed = commandInfo.ParseArgumentsValues(text);
            if (parsed.TryGetValue("dayOfWeek", out var dayOfWeekStr))
                int.TryParse(dayOfWeekStr, out dayOfWeek);
        }

        DateOnly neededDate = dateNow;

        if (dayOfWeek != -1)
        {
            while (neededDate.DayOfWeek != DayOfWeek.Sunday)
                neededDate = neededDate.AddDays(1);
            neededDate = neededDate.AddDays(dayOfWeek - 7);
        }
        
        TimetableMessageBuilder messageBuilder = new TimetableMessageBuilder(
                messages,
                cache,
                UserSettings.EventFilter,
                neededDate
            );
        
        messageBuilder.Build(ReplyText);

        List<DayOfWeek> firstLine = new List<DayOfWeek>();
        for (int i = 1; i < 3; i++)
            if (i != (int)neededDate.DayOfWeek)
                firstLine.Add((DayOfWeek)i);
        List<DayOfWeek> secondLine = new List<DayOfWeek>();
        for (int i = 3; i < 7; i++)
            if (i != (int)neededDate.DayOfWeek)
                secondLine.Add((DayOfWeek)i);
        Buttons.Add(firstLine.Select(e => 
                InlineKeyboardButton.WithCallbackData(
                    e.ToString(), 
                    $"{commandInfo.Name} dayOfWeek {(int)e}"))
            .ToList());
        Buttons.Add(secondLine.Select(e => 
            InlineKeyboardButton.WithCallbackData(
                e.ToString(), 
                $"{commandInfo.Name} dayOfWeek {(int)e}"))
            .ToList());

        if (Message.SourceType == UpdateType.CallbackQuery)
            _ = EditAsync();
        else 
            _ = SendAsync();
    }
}