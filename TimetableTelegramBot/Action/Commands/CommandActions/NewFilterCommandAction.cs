using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using TimetableDto.Timetable;
using TimetableTelegramBot.Model.Filter;
using TimetableTelegramBot.Model.Timetable;
using TimetableTelegramBot.Options;
using TimetableTelegramBot.Services;

namespace TimetableTelegramBot.Action.Commands.CommandActions;

public class NewFilterCommandAction(
    ILogger<NewFilterCommandAction> logger,
    IOptions<Messages> messages,
    IOptions<NewFilterCommandMessages> cmdMessages,
    ITimetableCache cache,
    [FromKeyedServices($"{nameof(NewFilterCommandAction)}_command")] CommandInfo cmdInfo,
    [FromKeyedServices($"{nameof(FilterCommandAction)}_command")]  CommandInfo filterCommandInfo,
    ITelegramBotClient tg
    ) : PlainTextCommandAction(tg, cmdInfo)
{
    private readonly CommandInfo _cmdInfo = cmdInfo;

    private void ToButtons<T>(IEnumerable<T> objects, 
        Func<T, string> name,
        Func<T, string> callback,
        int elementsPerRow = 3)
    {
        int j = 0;
        foreach (var obj in objects)
        {
            if (j == elementsPerRow)
            {
                NextButtonRow();
                j = 0;
            }
            BtnCallback(name(obj), callback(obj));
            j++;
        }
    }
    
    private void NameableToButtons(string arg, IEnumerable<INameable> nameless, CommandInfo info)
    {
        ToButtons(
            nameless,
            nameable => nameable.Name,
            nameable => info.ToText(args: [arg, nameable.Name]),
            2);
    }
    
    private void StudentRoleConstructor(IDictionary<string, string> args)
    {
        const string admissionYearArg = "admissionYear";
        const string courseNameArg = "courseName";
        args.TryGetValue(admissionYearArg, out var admissionYear);
        args.TryGetValue(courseNameArg, out var courseName);
        
        if (courseName != null 
            && admissionYear != null
            && int.TryParse(admissionYear, out var admissionYearInt))
        {
            List<GroupDto> groups = cache.Groups
                .Where(g =>
                {
                    var nameModel = GroupNameModel.Parse(g.Name);
                    return nameModel.AdmissionYear == admissionYearInt && nameModel.СourseName == courseName;
                } )
                .ToList();
            if (groups.Count == 0)
            {
                Line(cmdMessages.Value.GroupNotFound);
                return;
            }
            Line(cmdMessages.Value.Select.Group);
            NameableToButtons("group", groups, filterCommandInfo);
        }
        else if (admissionYear == null)
        {
            List<int> admissionYears = cache.Groups
                .Select(e => GroupNameModel.Parse(e.Name).AdmissionYear)
                .ToHashSet()
                .ToList();
            admissionYears.Sort();
            admissionYears.Reverse();
            //admissionYear, courseNum
            Dictionary<int, int> courseNums = admissionYears
                .Select((e, i) => new KeyValuePair<int, int>(e, i))
                .ToDictionary(e => e.Key, e => e.Value);
            Line(cmdMessages.Value.Select.AdmissionYear);
            ToButtons(courseNums,
                e => $"{e.Value + 1} курс",
                e => _cmdInfo.ToText(dictArgs: args, args: [admissionYearArg, e.Key.ToString()]),
                1);
        }
        else if (courseName == null)
        {
            HashSet<string> courseNames = cache.Groups
                .Select(e => GroupNameModel.Parse(e.Name).СourseName)
                .ToHashSet();
            Line(cmdMessages.Value.Select.СourseName);
            ToButtons(courseNames, 
                e => e, 
                e => _cmdInfo.ToText(dictArgs: args, args: [courseNameArg, e])
            );
        }
    }
    
    private void TeacherRoleConstructor(IDictionary<string, string> args)
    {
        const string teacherFirstCharArg = "teacherFirstChar";
        args.TryGetValue(teacherFirstCharArg, out var teacherFirstStr);

        if (teacherFirstStr != null)
        {
           HashSet<TeacherDto> teachers = cache.Teachers
                .Where(g => g.Name.StartsWith(teacherFirstStr))
                .ToHashSet();
            if (teachers.Count == 0)
            {
                Line(cmdMessages.Value.TeacherNotFound);
                return;
            }
            Line(cmdMessages.Value.Select.Surname);
            NameableToButtons("teacher", teachers, filterCommandInfo);
        }
        else
        {
            HashSet<char> firstChars = cache.Teachers
                .Select(e => e.Name[0])
                .ToHashSet();
            if (firstChars.Count == 0)
            {
                Line(cmdMessages.Value.TeacherNotFound);
                return;
            }
            Line(cmdMessages.Value.Select.SurnameFirstChar);
            ToButtons(
                firstChars,
                e => e.ToString(),
                e => _cmdInfo.ToText(dictArgs: args, args: [teacherFirstCharArg, e.ToString()]));
        }
    }
    
    private void RoomRoleConstructor(IDictionary<string, string> args)
    {
        const string roomFirstCharArg = "roomFirstChar";
        args.TryGetValue(roomFirstCharArg, out var roomFirstStr);

        if (roomFirstStr != null)
        {
           HashSet<RoomDto> rooms = cache.Rooms
                .Where(g => g.Name.StartsWith(roomFirstStr))
                .ToHashSet();
            if (rooms.Count == 0)
            {
                Line(cmdMessages.Value.RoomNotFound);
                return;
            }
            Line(cmdMessages.Value.Select.Room);
            NameableToButtons("room", rooms, filterCommandInfo);
        }
        else
        {
            HashSet<char> firstChars = cache.Rooms
                .Select(e => e.Name[0])
                .ToHashSet();
            if (firstChars.Count == 0)
            {
                Line(cmdMessages.Value.RoomNotFound);
                return;
            }
            Line(cmdMessages.Value.Select.RoomFirstChar);
            ToButtons(
                firstChars,
                e => e.ToString(),
                e => _cmdInfo.ToText(dictArgs: args, args: [roomFirstCharArg, e.ToString()]));
        }
    }

    private void NoRole()
    {
        Line(cmdMessages.Value.Select.Role);
        BtnCallback(
            cmdMessages.Value.Roles.Student, 
            _cmdInfo.ToText(args: ["role", ((int)LessonRole.Student).ToString()]), true
            );
        BtnCallback(
            cmdMessages.Value.Roles.Teacher,
            _cmdInfo.ToText(args: ["role", ((int)LessonRole.Teacher).ToString()]), true
            );
        BtnCallback(
            cmdMessages.Value.Roles.Room, 
            _cmdInfo.ToText(args: ["role", ((int)LessonRole.Room).ToString()]), true
            );
    }
    
    public override async Task ExecuteAsync()
    {
        IDictionary<string, string> args;
        
        try
        {
            args = _cmdInfo.ParseArgumentsValues(Message.Text);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Failed to parse arguments in {}", Message.Text);
            Line(messages.Value.IncorrectArguments);
            _ = FlushAsync();
            return;
        }

        LessonRole? role = null;
        if (args.TryGetValue("role", out var roleStr))
            if (int.TryParse(roleStr, out var roleInt))
                role = (LessonRole)roleInt;
        
        switch (role)
        {
            case LessonRole.Student: StudentRoleConstructor(args); break;
            case LessonRole.Teacher: TeacherRoleConstructor(args); break;
            case LessonRole.Room: RoomRoleConstructor(args); break;
            case null: NoRole(); break;
            default: NoRole(); break;
        }
        
        await FlushAsync();
    }
}