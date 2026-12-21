namespace TimetableTelegramBot.Options;

public class TimeModelOptions
{
    public Dictionary<string, string> DayOfWeekName { get; set; }
    public string TimeUrl { get; set; }
}

public class LessonTimeOptions
{
    public string From { get; set; }
    public string To { get; set; }
}


