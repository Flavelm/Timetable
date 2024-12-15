namespace TimetableTelegramBot.Options;

public class TimeModelOptions
{
    public string? ServerTimeOffset { get; set; }
    public Dictionary<string, string> DayOfWeekName { get; set; }
    //DayOfWeek
    public Dictionary<string, Dictionary<string, LessonTimeOptions>> DayOfWeekLessonTime { get; set; }
    //LessonOrdinalNumber, Timings
    public Dictionary<string, LessonTimeOptions> DefaultDayOfWeek { get; set; }
}

public class LessonTimeOptions
{
    public string From { get; set; }
    public string To { get; set; }
}


