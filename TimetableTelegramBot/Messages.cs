namespace TimetableTelegramBot;

public class Messages
{
    public Backend Backend { get; set; }
}

public class Backend
{
    public string Running { get; set; }
    public string Stopping { get; set; }
    public string FatalException { get; set; }
    public string OtherException { get; set; }
}

