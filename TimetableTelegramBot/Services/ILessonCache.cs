using TimetableDto.Timetable;
using TimetableTelegramBot.Model.Filter;
using TimetableTelegramBot.Model.Timetable;

namespace TimetableTelegramBot.Services;

public interface ILessonCache
{
    public DateOnly EarlyLimitDate { get; }
    public DateOnly LaterLimitDate { get; }
    public Task RefreshCacheIfNeeded();
    public LessonModel[] GetByFilter(FilterByRole filter, DateOnly dateOnly);
    public GroupDto? GetGroupByFilter(FilterByRole filter);
}