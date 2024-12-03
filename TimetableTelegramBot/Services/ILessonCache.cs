using TimetableTelegramBot.Model.Timetable;

namespace TimetableTelegramBot.Services;

public interface ILessonCache
{
    public LessonModel[] GetByDay(DateOnly date);
}