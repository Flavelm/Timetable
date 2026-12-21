using System.Collections.ObjectModel;
using System.Globalization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Types.ReplyMarkups;
using TimetableTelegramBot.Model.Filter;
using TimetableTelegramBot.Model.Timetable;
using TimetableTelegramBot.Options;
using TimetableTelegramBot.Services;
using TimetableTelegramBot.Services.MessageBuilder;
using IFilter = TimetableTelegramBot.Model.Filter.IFilter;

namespace TimetableTelegramBot.Action.Commands.CommandActions;

public class TimetableCommandAction(
    ITelegramBotClient tg, 
    IConfiguration configuration,
    IOptions<TimetableCommandMessages> messages,
    IOptions<SubscribeCommandMessages> messages1,
    ILessonCache cache,
    ILessonTimeService timeService,
    ModelFormatter formatter,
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

        CultureInfo dateCulture = CultureInfo.GetCultureInfo("en-US");
        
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
                if (!DateOnly.TryParse(dateStr, dateCulture, out neededDateWithoutOffset))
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
        foreach (var filter in filters)
            if (filter is FilterByRole filterByRole)
                neededDateLessons.AddRange(await cache.GetByFilter(filterByRole, neededDate));
        
        neededDateLessons = neededDateLessons
            .Where(e => e.Date == neededDate)
            .ToList();
        neededDateLessons.Sort((e0, e1) => e0.OrdinalNumber - e1.OrdinalNumber);
        
        List<Task> getTimes = new();
        foreach (var lessonModel in neededDateLessons)
            if (lessonModel.Time is null)
                getTimes.Add(lessonModel.UseTime(timeService));
        
        LessonRole[] byRole = filters
            .OfType<FilterByRole>()
            .Select(e => e.Role)
            .Distinct()
            .ToArray();
        
        foreach (var getTime in getTimes)
            await getTime;
        LessonModel[] visionLessons = neededDateLessons.Count > 0
            ? neededDateLessons.Select(lesson => LessonVisionModelFactory.Create(byRole, lesson)).ToArray()
            : Array.Empty<LessonModel>();

        LessonsDateModel lessonsDateModel = LessonsDateModel.From(
            neededDate,
            timeService.DayOfWeekName.TryGetValue(neededDateTimeOffset.DayOfWeek, out var name)
                ? name
                : neededDateTimeOffset.DayOfWeek.ToString(),
            visionLessons);
        
        ReplyText.Append(formatter.BuildModel(lessonsDateModel));

        List<InlineKeyboardButton> firstLine = new();
        if (neededDate > earlyLimitDate)
            firstLine.Add(InlineKeyboardButton.WithCallbackData(messages.Value.ArrowLeft, 
                $"{commandInfo.Name} date {neededDate.AddDays(-1).ToString("d", dateCulture)}"));
        if (neededDate != DateOnly.FromDateTime(DateTimeOffset.UtcNow.Add(serverOffset).DateTime))
            firstLine.Add(InlineKeyboardButton.WithCallbackData(messages.Value.Today, 
                commandInfo.Name));
        if (neededDate < laterLimitDate)
            firstLine.Add(InlineKeyboardButton.WithCallbackData(messages.Value.ArrowRight,
                $"{commandInfo.Name} date {neededDate.AddDays(1).ToString("d", dateCulture)}"));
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
