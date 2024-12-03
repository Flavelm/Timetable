using System.Collections.ObjectModel;
using System.Globalization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Types.ReplyMarkups;
using TimetableDto.Hook;
using TimetableDto.Timetable;
using TimetableTelegramBot.Backend;
using TimetableTelegramBot.Model.Filter;
using TimetableTelegramBot.Options;
using TimetableTelegramBot.Services.MessageBuilder;

namespace TimetableTelegramBot.Action.Commands.CommandActions;

public class TimetableCommandAction(
    ITelegramBotClient tg, 
    IServiceProvider serviceProvider,
    IConfiguration configuration,
    IOptions<TimetableCommandMessages> messages,
    IOptions<SubscribeCommandMessages> messages1,
    IBackendResponseCache cache,
    [FromKeyedServices($"{nameof(TimetableCommandAction)}_command")] CommandInfo commandInfo
    ) : PlainTextCommandAction(tg)
{
    private ReadOnlyDictionary<DayOfWeek, string> _dayOfWeekName = new(
        new Dictionary<DayOfWeek, string>
        {
            { DayOfWeek.Monday, messages.Value.DayOfWeekButtons.Monday },
            { DayOfWeek.Tuesday, messages.Value.DayOfWeekButtons.Tuesday },
            { DayOfWeek.Wednesday, messages.Value.DayOfWeekButtons.Wednesday },
            { DayOfWeek.Thursday, messages.Value.DayOfWeekButtons.Thursday },
            { DayOfWeek.Friday, messages.Value.DayOfWeekButtons.Friday },
            { DayOfWeek.Saturday, messages.Value.DayOfWeekButtons.Saturday },
            { DayOfWeek.Sunday, messages.Value.DayOfWeekButtons.Sunday }
        });
    
    public override async Task ExecuteAsync()
    {
        if (UserSettings == null
            || UserSettings.EventFilter is null or { Length: <= 0 })
        {
            Line(messages1.Value.FilterNotFound);
            _ = SendAsync();
            return;
        }
        
        TimeSpan serverOffset = TimeSpan.Zero;
        TimeSpan offset = TimeSpan.Zero;
        if (configuration.GetValue<TimeSpan?>("ServerTimeOffset") is { } o)
            serverOffset = o;
        
        DateOnly neededDateWithoutOffset = DateOnly.FromDateTime(DateTimeOffset.UtcNow.Add(serverOffset).DateTime);
        
        if (Message.Text is {  } text)
        {
            var parsed = commandInfo.ParseArgumentsValues(text);
            
            if (parsed.TryGetValue("dayOfWeek", out var dayOfWeekStr))
            {
                if (int.TryParse(dayOfWeekStr, out int dayOfWeek))
                {
                    DateOnly now = DateOnly.FromDateTime(DateTimeOffset.UtcNow.Add(serverOffset).DateTime);
                    while (now.DayOfWeek != DayOfWeek.Sunday)
                        now = now.AddDays(1);
                    neededDateWithoutOffset = now.AddDays(dayOfWeek - 6);
                }
            }
            else if (parsed.TryGetValue("date", out var dateStr))
            {
                DateOnly.TryParse(dateStr, out neededDateWithoutOffset);
            }
            if (parsed.TryGetValue("offset", out var offsetStr))
            {
                if (TimeSpan.TryParse(offsetStr, out var parsedOffset))
                    offset += parsedOffset;
            }
        }
        
        DateTimeOffset neededDateTimeOffsetWithoutOffset =
            neededDateWithoutOffset.ToDateTime(TimeOnly.FromDateTime(DateTimeOffset.UtcNow.Add(serverOffset).DateTime));
        
        DateTimeOffset neededDateTimeOffset = neededDateTimeOffsetWithoutOffset.Add(offset); 
        
        DateOnly neededDate = DateOnly.FromDateTime(neededDateTimeOffset.DateTime);

        List<TimetableLessonDto> neededDateLessons = new List<TimetableLessonDto>();
        
        DateOnly earlyLimitDate = DateOnly.FromDateTime(DateTime.Now);
        DateOnly laterLimitDate = DateOnly.FromDateTime(DateTime.Now);

        IEventFilter[] filters = UserSettings.EventFilter;
        foreach (var lesson in cache.Timetable)
        {
            if (DateOnly.TryParse(lesson.Date, out var lessonDate))
            {
                if (lessonDate < earlyLimitDate)
                    earlyLimitDate = lessonDate;
                if (lessonDate > laterLimitDate)
                    laterLimitDate = lessonDate;
            }
            if (filters.Count(ef => ef.Filter(lesson) && ef.Type == DtoType.Timetable) == filters.Length)
            {
                neededDateLessons.Add(lesson);
            }
        }

        neededDateLessons = neededDateLessons
            .Where(e => DateOnly.Parse(e.Date) == neededDate)
            .ToList();
        neededDateLessons.Sort((e0, e1) => e0.OrdinalNumber - e1.OrdinalNumber);

        LessonMessageBuilder messageBuilder = serviceProvider.GetRequiredService<LessonMessageBuilder>();
        messageBuilder.Date(neededDateTimeOffset.DateTime);
        Role[] byRole = filters
            .OfType<EventFilterByRole>()
            .Select(e => e.Role)
            .ToArray();
        if (neededDateLessons.Count > 0)
            foreach (var lesson in neededDateLessons)
                messageBuilder.Lesson(byRole, lesson);
        else
            messageBuilder.NoLessons();

        ReplyText.Append(messageBuilder.Build());

        List<InlineKeyboardButton> firstLine = new();
        if (neededDate > earlyLimitDate)
            firstLine.Add(InlineKeyboardButton.WithCallbackData("<-", 
                $"{commandInfo.Name} date {neededDate.AddDays(-1).ToString("d")}"));
        if (neededDate == DateOnly.FromDateTime(DateTime.Now))
            firstLine.Add(InlineKeyboardButton.WithCallbackData(messages.Value.Today, 
                $"{commandInfo.Name} date {neededDate.ToString("d")}"));
        if (neededDate < laterLimitDate)
            firstLine.Add(InlineKeyboardButton.WithCallbackData("->",
                $"{commandInfo.Name} date {neededDate.AddDays(1).ToString("d")}"));
        Buttons.Add(firstLine);
        
        var daysOfWeek = _dayOfWeekName
            .Select(e =>
                InlineKeyboardButton.WithCallbackData(
                    e.Value,
                    $"{commandInfo.Name} dayOfWeek {(int)e.Key - 1}"))
            .ToList();
        
        Buttons.Add(daysOfWeek.Slice(0, 4));
        Buttons.Add(daysOfWeek.Slice(4, 3));

        _ = FlushAsync();
    }
}