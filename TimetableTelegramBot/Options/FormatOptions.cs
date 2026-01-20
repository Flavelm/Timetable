namespace TimetableTelegramBot.Options;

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

