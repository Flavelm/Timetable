using System.Collections.ObjectModel;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Types.ReplyMarkups;
using TimetableDto.Timetable;
using TimetableTelegramBot.Model.Filter;
using TimetableTelegramBot.Model.Timetable;
using TimetableTelegramBot.Options;
using TimetableTelegramBot.Services;
using TimetableTelegramBot.Services.MessageBuilder;
using IFilter = TimetableTelegramBot.Model.Filter.IFilter;

namespace TimetableTelegramBot.Action.Commands.CommandActions;

public class TimetableCommandAction(
    ITelegramBotClient tg, 
    IServiceProvider serviceProvider,
    IConfiguration configuration,
    IOptions<TimetableCommandMessages> messages,
    IOptions<SubscribeCommandMessages> messages1,
    ILessonCache cache,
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
                    DateOnly GetFutureDateForDayOfWeek(DayOfWeek desiredDay)
                    {
                        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
                        int daysToAdd = ((int)desiredDay - (int)today.DayOfWeek + 7) % 7;
                        // Если дни прошли и результат 0, значит это тот же день на следующей неделе, иначе текущая неделя
                        return today.AddDays(daysToAdd == 0 ? 0 : daysToAdd);
                    }
                    neededDateWithoutOffset = GetFutureDateForDayOfWeek((DayOfWeek)dayOfWeek);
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

        List<LessonModel> neededDateLessons = new();
        
        DateOnly earlyLimitDate = cache.EarlyLimitDate;
        DateOnly laterLimitDate = cache.LaterLimitDate;

        IFilter[] filters = UserSettings.EventFilter;
        List<GroupDto> debugGroups = new();
        foreach (var filter in filters)
        {
            if (filter is FilterByRole filterByRole)
            {
                neededDateLessons.AddRange(cache.GetByFilter(filterByRole, neededDate));
                var group = cache.GetGroupByFilter(filterByRole);
                if (group != null)
                    debugGroups.Add(group);
            }
        }

        string debugGroup = string.Join(',', debugGroups.Select(e => e.Name));

        neededDateLessons = neededDateLessons
            .Where(e => e.Date == neededDate)
            .ToList();
        neededDateLessons.Sort((e0, e1) => e0.OrdinalNumber - e1.OrdinalNumber);

        LessonMessageBuilder messageBuilder = serviceProvider.GetRequiredService<LessonMessageBuilder>();
        messageBuilder.Date(neededDateTimeOffset.DateTime, debugGroup);
        LessonRole[] byRole = filters
            .OfType<FilterByRole>()
            .Select(e => e.Role)
            .ToArray();
        if (neededDateLessons.Count > 0)
            foreach (var lesson in neededDateLessons)
                messageBuilder.Lesson(byRole, lesson.ToDto());
        else
            messageBuilder.NoLessons();

        ReplyText.Append(messageBuilder.Build());

        List<InlineKeyboardButton> firstLine = new();
        if (neededDate > earlyLimitDate)
            firstLine.Add(InlineKeyboardButton.WithCallbackData(messages.Value.ArrowLeft, 
                $"{commandInfo.Name} date {neededDate.AddDays(-1).ToString("d")}"));
        if (neededDate != DateOnly.FromDateTime(DateTimeOffset.UtcNow.Add(serverOffset).DateTime))
            firstLine.Add(InlineKeyboardButton.WithCallbackData(messages.Value.Today, 
                commandInfo.Name));
        if (neededDate < laterLimitDate)
            firstLine.Add(InlineKeyboardButton.WithCallbackData(messages.Value.ArrowRight,
                $"{commandInfo.Name} date {neededDate.AddDays(1).ToString("d")}"));
        Buttons.Add(firstLine);
        
        var daysOfWeek = _dayOfWeekName
            .Select(e =>
                InlineKeyboardButton.WithCallbackData(
                    e.Value,
                    $"{commandInfo.Name} dayOfWeek {(int)e.Key}"))
            .ToList();
        
        Buttons.Add(daysOfWeek.Slice(0, 4));
        Buttons.Add(daysOfWeek.Slice(4, 3));

        _ = FlushAsync();
    }
}