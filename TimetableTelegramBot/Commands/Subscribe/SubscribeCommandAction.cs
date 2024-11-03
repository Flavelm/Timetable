using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using TimetableDto.Hook;
using TimetableDto.Timetable;
using TimetableTelegramBot.Backend;
using TimetableTelegramBot.Contexts;
using TimetableTelegramBot.Model;
using TimetableTelegramBot.Model.Filter;

namespace TimetableTelegramBot.Commands.Subscribe;

public class SubscribeCommandAction(
    ILogger<SubscribeCommandAction> logger,
    UserContext ctx,
    SubscribeCommandInfo commandInfo,
    IBackendResponseCache cache,
    IOptions<Messages> messages,
    ITelegramBotClient tg
) : PlainTextCommandAction(tg)
{
    private Dictionary<Role, string> role = new()
    {
        { Role.Student, messages.Value.Commands.Subscribe.FilterByGroup },
        { Role.Teacher, messages.Value.Commands.Subscribe.FilterByTeacher },
        { Role.Room, messages.Value.Commands.Subscribe.FilterByRoom }
    };
    
    private Dictionary<DtoType, string> meta = new()
    {
        { DtoType.Group, messages.Value.Commands.Subscribe.FilterByGroupMeta },
        { DtoType.Teacher, messages.Value.Commands.Subscribe.FilterByTeacherMeta },
        { DtoType.Room, messages.Value.Commands.Subscribe.FilterByRoomMeta },
        { DtoType.Week, messages.Value.Commands.Subscribe.FilterByWeeksMeta }
    };

    private string IdToName(EventFilterByLesson filterByLesson)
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
    
    public override async Task ExecuteAsync(Message message, UpdateType updateType)
    {
        Message = message;
        if (message.Text is null || message.From is null)
            return;
        
        string text = message.Text;

        IDictionary<string, string>? args;
        try
        {
            args = commandInfo.ParseArgumentsValues(text);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Failed to parse arguments");
            Line(messages.Value.Commands.Subscribe.IncorrectArguments);
            _ = SendResponseAsync();
            return;
        }

        if (args is null or { Count: <= 0 })
        {
            Lines(messages.Value.Commands.Subscribe.Help);
            Line(messages.Value.Commands.Subscribe.CurrentFilters);
            UserSettingsModel? settings = await ctx.UserSettings
                .FirstOrDefaultAsync(e => e.TelegramId == message.From.Id);
            if (settings is null 
                or { EventFilter: null } 
                or { EventFilter.Length: <= 0 })
            {
                Line(messages.Value.Commands.Subscribe.NoFilter);
                _ = SendResponseAsync();
                return;
            }
            foreach (var filter in settings.EventFilter)
            {
                switch (filter)
                {
                    case EventFilterByLesson eventFilter:
                        Line(string.Format(role[eventFilter.Role], IdToName(eventFilter)));
                        break;
                    case EventFilterByMeta eventFilter:
                        Line(meta[eventFilter.Type]);
                        break;
                }
            }
            _ = SendResponseAsync();
            return;
        }
        
        List<IEventFilter> eventFilters = new List<IEventFilter>(3);

        foreach (var keyPair in args)
        {
            switch (keyPair.Key)
            {
                case "group":
                    var group = cache.Groups.FirstOrDefault(e => e.Name == keyPair.Value);
                    if (group is null)
                    {
                        Line(messages.Value.Commands.Subscribe.GroupNotFound);
                        _ = SendResponseAsync();
                        return;
                    }
                    
                    eventFilters.Add(new EventFilterByLesson(Role.Student, group.Id));
                    break;
                case "teacher":
                    var teacher = cache.Teachers.FirstOrDefault(e => e.Name.Contains(keyPair.Value));
                    if (teacher is null)
                    {
                        Line(messages.Value.Commands.Subscribe.TeacherNotFound);
                        _ = SendResponseAsync();
                        return;
                    }
                    
                    eventFilters.Add(new EventFilterByLesson(Role.Teacher, teacher.Id));
                    break;
                case "room":
                    var room = cache.Rooms.FirstOrDefault(e => e.Name == keyPair.Value);
                    if (room is null)
                    {
                        Line(messages.Value.Commands.Subscribe.RoomNotFound);
                        _ = SendResponseAsync();
                        return;
                    }
                    
                    eventFilters.Add(new EventFilterByLesson(Role.Room, room.Id));
                    break;
            }
        }
        
        long senderId = message.From.Id;
        UserSettingsModel? settingsModel = await ctx.UserSettings.FirstOrDefaultAsync(e => e.TelegramId == senderId);

        if (settingsModel is null)
        {
            var newSettingsModel = new UserSettingsModel
            {
                TelegramId = senderId,
                SystemMessagesEnabled = false,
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
        
        Line(messages.Value.Commands.Subscribe.Successfully);
        _ = SendResponseAsync();
    }
}