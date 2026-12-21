using System.Collections.Immutable;
using Time.Options;
using Microsoft.Extensions.Options;
using Time.Model;
using Time.Model.Lesson;

namespace Time.Service.LessonTimeService;

public class AppOptionsLessonTimeService : ILessonTimeService, IDisposable
{
    private readonly IDisposable? _subscribeDisposable;

    private LessonDay Default { get; set; }
    private IDictionary<DayOfWeek, LessonDay> Days { get; set; }
    private TimeSpan Offset { get; set; }

    public AppOptionsLessonTimeService(IOptionsMonitor<TimeModelOptions> options)
    {
        _subscribeDisposable = options.OnChange(OptionsOnChange);
        TimeModelOptions opt = options.CurrentValue;

        SetFrom(opt);
    }

    private void SetFrom(TimeModelOptions opt)
    {
        Default = LessonDay.From(opt.DefaultDayOfWeek);
        Days = opt.DayOfWeekLessonTime
            .ToImmutableDictionary(
                e => Enum.Parse<DayOfWeek>(e.Key),
                e => LessonDay.From(e.Value)
            );
        if (opt.ServerTimeOffset is { } o)
            Offset = TimeSpan.Parse(o);
        else
            Offset = TimeSpan.Zero;
    }

    public Task<LessonTime?> GetTimeAsync(LessonModel dto) => 
        Task.FromResult(GetTime(dto.Date.DayOfWeek, dto.OrdinalNumber));

    private LessonTime? GetTime(DayOfWeek dayOfWeek, int ordinalNumber)
    {
        LessonDay lessonDay = Default;
        if (Days.TryGetValue(dayOfWeek, out var lessonDayValue))
            lessonDay = lessonDayValue;
        LessonTime? lessonTime = null;
        if (lessonDay.TimeModels.TryGetValue(ordinalNumber, out var lessonTimeValue))
            lessonTime = lessonTimeValue;
        /*if (lessonTime is not null)
            return lessonTime.Value.Add(Offset);*/
        //return null;
        return lessonTime;
    }
    
    private void OptionsOnChange(TimeModelOptions opt, string? name)
    {
        SetFrom(opt);
    }

    public void Dispose()
    {
        _subscribeDisposable?.Dispose();
    }
    
    private class LessonDay
    {
        //int is OrdinalNumber
        public Dictionary<int, LessonTime> TimeModels { get; }

        private LessonDay(Dictionary<int, LessonTime> lessonTimes)
        {
            TimeModels = lessonTimes;
        }

        public static LessonDay From(IDictionary<string, LessonTimeOptions> timeOptionsMap)
        {
            return new LessonDay(timeOptionsMap
                .ToDictionary(
                    e => int.Parse(e.Key),
                    e => LessonTime.From(TimeResolverType.DICT, e.Value.From, e.Value.To)
                ));
        }
    }
}