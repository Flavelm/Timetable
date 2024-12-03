namespace TimetableTelegramBot.Options;

public class FormatOptions
{
    public ModelFormatOptions LessonTimeModel { get; set; }
    public ModelFormatOptions MoodleModel { get; set; }
    public ModelFormatOptions LessonModel { get; set; }
    public LessonDayFormatOptions LessonDay { get; set; }
}

public class ModelFormatOptions
{
    public string Format { get; set; }
    public PropertiesFormatOptions[] Properties { get; set; }
}

public class PropertiesFormatOptions
{
    public string[] Role { get; set; }
    public string Format { get; set; }
    public string[] Property { get; set; }
    public Dictionary<string, string>? Map { get; set; }
}

public class LessonDayFormatOptions
{
    public string TimetableHeader { get; set; }
    public string DayOff { get; set; }
}


