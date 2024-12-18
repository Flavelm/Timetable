using TimetableTelegramBot.Model.Timetable;

namespace TimetableTelegramBot.Services;

public interface ILessonTimeService
{
    public IDictionary<DayOfWeek, string> DayOfWeekName { get; }
    public LessonDayModel Default { get; }
    public IDictionary<DayOfWeek, LessonDayModel> Days { get; }

    public LessonTimeModel? GetTime(int ordinalNumber, DateOnly dateOnly, int studyForm);
    public LessonTimeModel? GetTime(DayOfWeek dayOfWeek, int ordinalNumber);
}