using System.Collections.ObjectModel;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using TimetableDto.Hook;
using TimetableDto.Timetable;
using TimetableTelegramBot.Backend;
using TimetableTelegramBot.Contexts;
using TimetableTelegramBot.Model;
using TimetableTelegramBot.Model.Filter;

namespace TimetableTelegramBot.Action.Commands.Filter;

public class FilterCommandAction(
    ILogger<FilterCommandAction> logger,
    UserContext ctx,
    [FromKeyedServices($"{nameof(FilterCommandAction)}_command")] CommandInfo commandInfo,
    IBackendResponseCache cache,
    IOptions<Messages> messages,
    ITelegramBotClient tg
) : PlainTextCommandAction(tg)
{
    private readonly Dictionary<Role, string> _messageByRole = new(
        new Dictionary<Role, string>
        {
            { Role.Student, messages.Value.Commands.Filter.FilterByGroup },
            { Role.Teacher, messages.Value.Commands.Filter.FilterByTeacher },
            { Role.Room, messages.Value.Commands.Filter.FilterByRoom }
        });
    
    private readonly ReadOnlyDictionary<Role, string> _messageNotFoundByRole = new(
        new Dictionary<Role, string>
        {
            { Role.Student, messages.Value.Commands.Filter.GroupNotFound },
            { Role.Teacher, messages.Value.Commands.Filter.TeacherNotFound },
            { Role.Room, messages.Value.Commands.Filter.RoomNotFound }
        });
    
    private readonly ReadOnlyDictionary<DtoType, string> _messageByMeta = new(
        new Dictionary<DtoType, string>
        {
            { DtoType.Group, messages.Value.Commands.Filter.FilterByGroupMeta },
            { DtoType.Teacher, messages.Value.Commands.Filter.FilterByTeacherMeta },
            { DtoType.Room, messages.Value.Commands.Filter.FilterByRoomMeta },
            { DtoType.Week, messages.Value.Commands.Filter.FilterByWeeksMeta }
        });
    
    private string FilterToName(EventFilterByLesson filterByLesson)
    {
        switch (filterByLesson.Role)
        {
            case Role.Student:
                var group = cache.Groups.FirstOrDefault(e => e.Id == filterByLesson.RoleId);
                return group?.Name ?? filterByLesson.RoleId.ToString();
            case Role.Teacher:
                var teacher = cache.Teachers.FirstOrDefault(e => e.Id == filterByLesson.RoleId);
                return teacher?.Name ?? filterByLesson.RoleId.ToString();
            case Role.Room:
                var room = cache.Rooms.FirstOrDefault(e => e.Id == filterByLesson.RoleId);
                return room?.Name ?? filterByLesson.RoleId.ToString();
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    private EventFilterByLesson? NameToFilter(Role role, string name)
    {
        INameable? dto = null;
        
        switch (role)
        {
            case Role.Student: dto = cache.Groups.FirstOrDefault(e => e.Name == name); break;
            case Role.Teacher: dto = cache.Teachers.FirstOrDefault(e => e.Name.Contains(name)); break;
            case Role.Room: dto = cache.Rooms.FirstOrDefault(e => e.Name == name); break;
        }

        return dto is null ? null : new EventFilterByLesson(role, dto.Id);
    }
    
    public override async Task ExecuteAsync()
    {
        if (Message.Text is null || Message.From is null)
            return;
        
        string? text = Message.Text;

        IDictionary<string, string>? args;
        try
        {
            args = commandInfo.ParseArgumentsValues(text);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Failed to parse arguments");
            Line(messages.Value.Commands.Filter.IncorrectArguments);
            _ = SendResponseAsync();
            return;
        }

        if (args is null or { Count: <= 0 })
        {
            Lines(messages.Value.Commands.Filter.Help);
            Line(messages.Value.Commands.Filter.CurrentFilters);
            UserSettingsModel? settings = await ctx.Profile
                .Include(e => e.Settings)
                .Where(e => e.Type == ProfileType.Telegram)
                .Where(e => ((TelegramProfileModel)e).ProfileId == Message.From.Id)
                .Select(e => e.Settings)
                .FirstOrDefaultAsync();
            if (settings is null 
                or { EventFilter: null } 
                or { EventFilter.Length: <= 0 })
            {
                Line(messages.Value.Commands.Filter.NoFilter);
                _ = SendResponseAsync();
                return;
            }
            foreach (var filter in settings.EventFilter)
            {
                switch (filter)
                {
                    case EventFilterByLesson eventFilter:
                        Line(string.Format(_messageByRole[eventFilter.Role], FilterToName(eventFilter)));
                        break;
                    case EventFilterByMeta eventFilter:
                        Line(_messageByMeta[eventFilter.Type]);
                        break;
                }
            }
            _ = SendResponseAsync();
            return;
        }
        
        List<IEventFilter> eventFilters = new List<IEventFilter>(3);

        foreach (var keyPair in args)
        {
            Role? role = null;
            
            switch (keyPair.Key)
            { 
                case "group": role = Role.Student; break; 
                case "teacher": role = Role.Teacher; break;
                case "room": role = Role.Room; break;
            }
            
            if (role == null)
                throw new UnreachableException();

            var filter = NameToFilter(role.Value, keyPair.Value);
            if (filter == null)
            {
                
                Line(_messageNotFoundByRole[role.Value]);
                _ = SendResponseAsync();
                return;

            }
            
            eventFilters.Add(filter);
        }
        
        long senderId = Message.From.Id;
        UserSettingsModel? settingsModel = await ctx.Profile
            .Include(e => e.Settings)
            .Where(e => e.Type == ProfileType.Telegram)
            .Where(e => ((TelegramProfileModel)e).ProfileId == senderId)
            .Select(e => e.Settings)
            .FirstOrDefaultAsync();

        if (settingsModel is null)
        {
            var newSettingsModel = new UserSettingsModel
            {
                Profiles = new List<ProfileModel>
                {
                    Message.From.ToProfile()
                },
                IsSubscribed = false,
                EventFilter = eventFilters.ToArray()
            };
            ctx.UserSettings.Add(newSettingsModel);
        }
        else
        {
            settingsModel.EventFilter = eventFilters.ToArray();
            ctx.UserSettings.Update(settingsModel);
        }
        
        _ = ctx.SaveChangesAsync();
        
        Line(messages.Value.Commands.Filter.Successfully);
        _ = SendResponseAsync();
    }
}