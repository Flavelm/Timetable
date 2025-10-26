using System.Collections.Immutable;
using Microsoft.Extensions.Options;
using TimetableTelegramBot.Client;
using TimetableTelegramBot.Model.Timetable;
using TimetableTelegramBot.Options;

namespace TimetableTelegramBot.Services;

public class LessonTimeService : ILessonTimeService, IDisposable
{
    private readonly IDisposable? _subscribeDisposable;
    private readonly TimeClient _client;

    public IDictionary<DayOfWeek, string> DayOfWeekName { get; private set; }
    public LessonDayModel Default => throw new NotImplementedException();
    public IDictionary<DayOfWeek, LessonDayModel> Days => throw new NotImplementedException();

    public LessonTimeService(IOptionsMonitor<TimeModelOptions> options, TimeClient client)
    {
        _client = client;

        void SetOptions(TimeModelOptions opt, string? _) => 
            DayOfWeekName = opt.DayOfWeekName.ToImmutableDictionary(e => Enum.Parse<DayOfWeek>(e.Key), e => e.Value);

        _subscribeDisposable = options.OnChange(SetOptions);
        SetOptions(options.CurrentValue, null);
    }

    public Task<LessonTimeModel?> GetTime(LessonModel model) =>
        _client.PostTimeAsync(model.ToDto());

    public void Dispose() => _subscribeDisposable?.Dispose();
}