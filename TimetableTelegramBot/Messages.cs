namespace TimetableTelegramBot;

public class Messages
{
    public string InternalError { get; set; }
    public CommandMessages Commands { get; set; }
    public BackendMessages Backend { get; set; }
}

public class BackendMessages
{
    public string Running { get; set; }
    public string Stopping { get; set; }
    public string FatalException { get; set; }
    public string OtherException { get; set; }
}

public class CommandMessages
{
    public SubscribeCommandMessages Subscribe { get; set; }
}

public class SubscribeCommandMessages
{
    public string IncorrectArguments { get; set; }
    public string GroupNotFound { get; set; }
    public string TeacherNotFound { get; set; }
    public string RoomNotFound { get; set; }
    public string Successfully { get; set; }
}
