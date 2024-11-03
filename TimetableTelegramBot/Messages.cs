namespace TimetableTelegramBot;

public class Messages
{
    public string InternalError { get; set; }
    public string InternalErrorAdmin { get; set; }
    public CommandMessages Commands { get; set; }
    public BroadcastMessages Broadcast { get; set; }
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
    public StartCommandMessages Start { get; set; }
    public SubscribeCommandMessages Subscribe { get; set; }
    public AboutCommandMessages About { get; set; }
}

public class SubscribeCommandMessages
{
    public string[] Help { get; set; }
    public string CurrentFilters { get; set; }
    public string NoFilter { get; set; }
    public string FilterByGroup { get; set; }
    public string FilterByTeacher { get; set; }
    public string FilterByRoom { get; set; }
    public string FilterByGroupMeta { get; set; }
    public string FilterByTeacherMeta { get; set; }
    public string FilterByRoomMeta { get; set; }
    public string FilterByWeeksMeta { get; set; }
    public string IncorrectArguments { get; set; }
    public string GroupNotFound { get; set; }
    public string TeacherNotFound { get; set; }
    public string RoomNotFound { get; set; }
    public string Successfully { get; set; }
}

public class StartCommandMessages
{
    public string[] Welcome { get; set; }
}

public class AboutCommandMessages
{
    public string[] Message { get; set; }
}

public class BroadcastMessages
{
    public LessonMessages Lesson { get; set; }
}

public class LessonMessages
{
    public object[] Removed { get; set; }
    public object[] Added { get; set; }
    public object[] Replaced { get; set; }
}


