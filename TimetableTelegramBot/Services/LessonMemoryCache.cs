using TimetableTelegramBot.Backend;
using TimetableTelegramBot.Model.Timetable;

namespace TimetableTelegramBot.Services;

public class LessonMemoryCache(IBackendResponseCache responseCache) : ILessonCache
{
    public LessonModel[] GetByDay(DateOnly date)
    {
        return responseCache
            .Timetable
            .Select(LessonModel.From)
            .Where(e => e.Date == date)
            .ToArray();
    }
}