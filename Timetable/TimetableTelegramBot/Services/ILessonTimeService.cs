using TimetableTelegramBot.Model.Timetable;

namespace TimetableTelegramBot.Services;

public interface ILessonTimeService
{
    public IDictionary<DayOfWeek, string> DayOfWeekName { get; }
    
    public Task<LessonTimeModel?> GetTime(LessonModel model);
}