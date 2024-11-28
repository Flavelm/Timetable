using TimetableTelegramBot.Action.Commands;

namespace TimetableTelegramBot.Options;

public class Messages
{
    public string InternalError { get; set; }
    public string InternalErrorAdmin { get; set; }
    public string IncorrectArguments { get; set; }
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
    public NewFilterCommandMessages NewFilter { get; set; }
    public FilterCommandMessages Filter { get; set; }
    public SubscribeCommandMessages Subscribe { get; set; }
    public TimetableCommandMessages Timetable { get; set; }
    public AboutCommandMessages About { get; set; }
}

public class SubscribeCommandMessages
{
    public string FilterNotFound { get; set; }
    public string UnsubscribedButton { get; set; }
    public string SubscribedButton { get; set; }
    public string SuccessfullyUnsubscribed { get; set; }
    public string SuccessfullySubscribed { get; set; }
}

public class TimetableCommandMessages
{
    public string ArgumentsCombinedError { get; set; }
    public string[] TimetableHeader { get; set; }
    public string FilterByTeacherOrRoom { get; set; }
    public string DayOff { get; set; }
    public string[] Lesson { get; set; }
    public string Today { get; set; }
    public TimetableDayOfWeekMessages TimetableDayOfWeek { get; set; }
    public DayOfWeekButtons DayOfWeekButtons { get; set; }
    public MoodleMessages Moodle { get; set; }
}

public class TimetableDayOfWeekMessages
{
    public string Monday { get; set; }
    public string Tuesday { get; set; }
    public string Wednesday { get; set; }
    public string Thursday { get; set; }
    public string Friday { get; set; }
    public string Saturday { get; set; }
    public string Sunday { get; set; }
}

public class DayOfWeekButtons
{
    public string Monday { get; set; }
    public string Tuesday { get; set; }
    public string Wednesday { get; set; }
    public string Thursday { get; set; }
    public string Friday { get; set; }
    public string Saturday { get; set; }
    public string Sunday { get; set; }
}

public class MoodleMessages
{
    public string Format { get; set; }
    public string Resource { get; set; }
    public string Task { get; set; }
    public string Meeting { get; set; }
    public string MeetingRecord { get; set; }
}

public class NewFilterCommandMessages
{
    public string NotImplemented { get; set; }
    public string GroupNotFound { get; set; }
    public string TeacherNotFound { get; set; }
    public string RoomNotFound { get; set; }
    public NewFilterCommandSelectMessages Select { get; set; }
    public NewFilterCommandRolesMessages Roles { get; set; }
}

public class NewFilterCommandSelectMessages
{
    public string Role { get; set; }
    public string AdmissionYear { get; set; }
    public string СourseName { get; set; }
    public string Group { get; set; }
    public string SurnameFirstChar { get; set; }
    public string Surname { get; set; }
    public string RoomFirstChar { get; set; }
    public string Room { get; set; }
}

public class NewFilterCommandRolesMessages
{
    public string Student { get; set; }
    public string Teacher { get; set; }
    public string Room { get; set; }
}



public class FilterCommandMessages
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
    public string GroupNotFound { get; set; }
    public string TeacherNotFound { get; set; }
    public string RoomNotFound { get; set; }
    public string Successfully { get; set; }
    public string ProfileNotFound { get; set; }
    public CommandActionButton NewFilterButton { get; set; }
    public CommandActionButton ReplaceFilterButton { get; set; }
    public CommandActionButton[] FilterSuccessfullyAppliedButton { get; set; }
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
    public string NotificationFooter { get; set; }
}

public class LessonMessages
{
    public string[] Removed { get; set; }
    public string[] Added { get; set; }
    public string[] Replaced { get; set; }
}


