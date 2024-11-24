using System.Diagnostics;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SQLitePCL;
using Telegram.Bot;
using Telegram.Bot.Types.ReplyMarkups;
using TimetableDto.Timetable;
using TimetableTelegramBot.Action.Commands.Filter;
using TimetableTelegramBot.Backend;
using TimetableTelegramBot.Model.Filter;

namespace TimetableTelegramBot.Action.Commands.NewFilter;

public class NewFilterCommandAction(
    ILogger<NewFilterCommandAction> logger,
    IOptions<Messages> messages,
    IOptions<NewFilterCommandMessages> cmdMessages,
    IBackendResponseCache cache,
    [FromKeyedServices($"{nameof(NewFilterCommandAction)}_command")] CommandInfo cmdInfo,
    [FromKeyedServices($"{nameof(FilterCommandAction)}_command")]  CommandInfo filterCommandInfo,
    ITelegramBotClient tg
    ) : PlainTextCommandAction(tg, cmdInfo)
{
    private readonly CommandInfo _cmdInfo = cmdInfo;

    private void StudentRoleConstructor(IDictionary<string, string> args)
    {
        args.TryGetValue("admissionYear", out var admissionYear);
        args.TryGetValue("courseName", out var courseName);
        
        if (courseName != null 
            && admissionYear != null
            && int.TryParse(admissionYear, out var admissionYearInt))
        {
            List<GroupDto> groups = cache.Groups
                    .Where(g => g.AsGroupName.AdmissionYear == admissionYearInt)
                    .Where(g => g.AsGroupName.СourseName == courseName)
                    .ToList();
            if (groups.Count == 0)
            {
                Line(cmdMessages.Value.GroupNotFound);
                return;
            }
            Line(cmdMessages.Value.Select.Group);
            GroupDto? before = null;
            foreach (var group in groups)
            {
                if (before == null)
                {
                    before = group;
                    continue;
                }
                NextButtonRow();
                BtnCallback(before.Name, filterCommandInfo.ToText(args: ["group", before.Name]));
                BtnCallback(group.Name, filterCommandInfo.ToText(args: ["group", group.Name]));
                before = null;
            }
            if (before is {})
                BtnCallback(before.Name, filterCommandInfo.ToText(args: ["group", before.Name]), true);
            return;
        }

        if (admissionYear == null)
        {
            List<int> admissionYears = cache.Groups
                .Select(e => e.AsGroupName.AdmissionYear)
                .ToHashSet()
                .ToList();
            admissionYears.Sort();
            admissionYears.Reverse();
            //admissionYear, courseNum
            Dictionary<int, int> courseNums = admissionYears
                .Select((e, i) => new KeyValuePair<int, int>(e, i))
                .ToDictionary(e => e.Key, e => e.Value);
            Line(cmdMessages.Value.Select.AdmissionYear);
            foreach (var keyPair in courseNums)
                BtnCallback(
                    $"{keyPair.Value + 1} курс", 
                    _cmdInfo.ToText(dictArgs: args, args: ["admissionYear", keyPair.Key.ToString()]),
                    true
                    );
            return;
        }
        
        if (courseName == null)
        {
            HashSet<string> courseNames = cache.Groups
                .Select(e => e.AsGroupName.СourseName)
                .ToHashSet();
            Line(cmdMessages.Value.Select.СourseName);
            int j = 0;
            foreach (var courseName0 in courseNames)
            {
                if (j == 3)
                {
                    NextButtonRow();
                    j = 0;
                }
                BtnCallback(
                    courseName0,
                    _cmdInfo.ToText(dictArgs: args, args: ["courseName", courseName0])
                );
                j++;
            }
            return;
        }
    }
    
    private void TeacherRoleConstructor(IDictionary<string, string> args)
    {
        args.TryGetValue("teacherFirstChar", out var teacherFirstChar);

        if (teacherFirstChar != null)
        {
            
        }
        
        Line(cmdMessages.Value.NotImplemented);
    }
    
    private void RoomRoleConstructor(IDictionary<string, string> args)
    {
        
    }

    private void NoRole()
    {
        Line(cmdMessages.Value.Select.Role);
        BtnCallback(
            cmdMessages.Value.Roles.Student, 
            _cmdInfo.ToText(args: ["role", ((int)Role.Student).ToString()]), true
            );
        BtnCallback(
            cmdMessages.Value.Roles.Teacher,
            _cmdInfo.ToText(args: ["role", ((int)Role.Teacher).ToString()]), true
            );
        BtnCallback(
            cmdMessages.Value.Roles.Room, 
            _cmdInfo.ToText(args: ["role", ((int)Role.Room).ToString()]), true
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

        Role? role = null;
        if (args.TryGetValue("role", out var roleStr))
            if (int.TryParse(roleStr, out var roleInt))
                role = (Role)roleInt;
        
        switch (role)
        {
            case Role.Student: StudentRoleConstructor(args); break;
            case Role.Teacher: TeacherRoleConstructor(args); break;
            case Role.Room: RoomRoleConstructor(args); break;
            case null: NoRole(); break;
            default: NoRole(); break;
        }
        
        await FlushAsync();
    }
}