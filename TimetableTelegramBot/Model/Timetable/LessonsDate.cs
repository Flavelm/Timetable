using TimetableTelegramBot.Services;

namespace TimetableTelegramBot.Model.Timetable;

public class LessonsDateModel
{
    public DateOnly Date { get; private init; }
    public LessonModel[] Lessons { get; private init; }
    
    private LessonsDateModel() {  }
    
    public static LessonsDateModel From(DateOnly date, LessonModel[] lessons, ILessonTimeService lessonTimeService)
    {
        if (lessons is null)
            throw new ArgumentException("Lessons cannot be null!");
        if (lessons.Count(e => e.Date != date) > 0)
            throw new ArgumentException("Date in lesson and in argument not equals", nameof(lessons));
        foreach (var lesson in lessons)
            lesson.UseTime(lessonTimeService);
        return new LessonsDateModel
        {
            Date = date,
            Lessons = lessons
        };
    }
}