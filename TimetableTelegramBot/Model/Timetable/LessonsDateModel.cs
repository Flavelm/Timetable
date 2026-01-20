namespace TimetableTelegramBot.Model.Timetable;

public class LessonsDateModel
{
    public DateOnly Date { get; private init; }
    public string DayOfWeekName { get; private init; } = string.Empty;
    public IReadOnlyCollection<LessonModel> Lessons { get; private init; } = Array.Empty<LessonModel>();
    
    private LessonsDateModel() {  }
    
    public static LessonsDateModel From(DateOnly date, string dayName, IReadOnlyCollection<LessonModel> lessons)
    {
        if (string.IsNullOrWhiteSpace(dayName))
            throw new ArgumentException("Day name is required", nameof(dayName));
        ArgumentNullException.ThrowIfNull(lessons);

        if (lessons.Count > 0 && lessons.Any(l => l.Date != date))
            throw new ArgumentException("All lessons must belong to the provided date.", nameof(lessons));

        return new LessonsDateModel
        {
            Date = date,
            DayOfWeekName = dayName,
            Lessons = lessons
        };
    }
}
