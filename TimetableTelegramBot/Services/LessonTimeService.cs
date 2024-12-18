using System.Collections.Immutable;
using Microsoft.Extensions.Options;
using TimetableTelegramBot.Model.Timetable;
using TimetableTelegramBot.Options;

namespace TimetableTelegramBot.Services;

public class LessonTimeService : ILessonTimeService, IDisposable
{
    private readonly IDisposable? _subscribeDisposable;
    private readonly ILessonTimeService? _upstream;
    private readonly IExceptionReport _report;

    public IDictionary<DayOfWeek, string> DayOfWeekName { get; private set; }
    public LessonDayModel Default { get; private set; }
    public IDictionary<DayOfWeek, LessonDayModel> Days { get; private set; }
    public TimeSpan Offset { get; private set; }

    public LessonTimeService(IOptionsMonitor<TimeModelOptions> options, ILessonTimeService? upstream, IExceptionReport report)
    {
        _upstream = upstream;
        _report = report;
        _subscribeDisposable = options.OnChange(OptionsOnChange);
        TimeModelOptions opt = options.CurrentValue;

        SetFrom(opt);
    }

    private void SetFrom(TimeModelOptions opt)
    {
       DayOfWeekName = opt.DayOfWeekName
            .ToImmutableDictionary(
                e => Enum.Parse<DayOfWeek>(e.Key),
                e => e.Value
            );
        
        Default = LessonDayModel.From(opt.DefaultDayOfWeek);
        Days = opt.DayOfWeekLessonTime
            .ToImmutableDictionary(
                e => Enum.Parse<DayOfWeek>(e.Key),
                e => LessonDayModel.From(e.Value)
            );
        if (opt.ServerTimeOffset is { } o)
            Offset = TimeSpan.Parse(o);
        else
            Offset = TimeSpan.Zero;
    }

    public LessonTimeModel? GetTime(int ordinalNumber, DateOnly dateOnly, int studyForm)
    {
        LessonTimeModel? lessonTimeModel = null;
        try
        {
            lessonTimeModel = _upstream?.GetTime(ordinalNumber, dateOnly, studyForm);
        }
        catch (Exception e)
        {
            _report.Report(e);
        }
        finally
        {
            lessonTimeModel ??= GetTime(dateOnly.DayOfWeek, ordinalNumber);
        }
        
        return lessonTimeModel;
    }

    public LessonTimeModel? GetTime(DayOfWeek dayOfWeek, int ordinalNumber)
    {
        LessonDayModel lessonDay = Default;
        if (Days.TryGetValue(dayOfWeek, out var lessonDayValue))
            lessonDay = lessonDayValue;
        LessonTimeModel? lessonTime = null;
        if (lessonDay.TimeModels.TryGetValue(ordinalNumber, out var lessonTimeValue))
            lessonTime = lessonTimeValue;
        //Ну ты конченый? Ну какой offset? В конфиге статика!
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
}