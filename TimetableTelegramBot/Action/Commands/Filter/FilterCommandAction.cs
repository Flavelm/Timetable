using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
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
    IOptions<FilterCommandMessages> messages,
    IOptions<Messages> gMessages,
    ITelegramBotClient tg
) : PlainTextCommandAction(tg, commandInfo)
{
    private readonly Dictionary<Role, string> _messageByRole = new(
        new Dictionary<Role, string>
        {
            { Role.Student, messages.Value.FilterByGroup },
            { Role.Teacher, messages.Value.FilterByTeacher },
            { Role.Room, messages.Value.FilterByRoom }
        });
    
    private readonly ReadOnlyDictionary<Role, string> _messageNotFoundByRole = new(
        new Dictionary<Role, string>
        {
            { Role.Student, messages.Value.GroupNotFound },
            { Role.Teacher, messages.Value.TeacherNotFound },
            { Role.Room, messages.Value.RoomNotFound }
        });
    
    private readonly ReadOnlyDictionary<DtoType, string> _messageByMeta = new(
        new Dictionary<DtoType, string>
        {
            { DtoType.Group, messages.Value.FilterByGroupMeta },
            { DtoType.Teacher, messages.Value.FilterByTeacherMeta },
            { DtoType.Room, messages.Value.FilterByRoomMeta },
            { DtoType.Week, messages.Value.FilterByWeeksMeta }
        });

    private readonly CommandInfo _commandInfo = commandInfo;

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
            args = _commandInfo.ParseArgumentsValues(text);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Failed to parse arguments");
            Line(gMessages.Value.IncorrectArguments);
            _ = SendResponseAsync();
            return;
        }

        long senderId = Message.From.Id;

        ProfileModel? profile = ctx.Profile
            .Include(e => e.Settings)
            .FirstOrDefault(e => ((TelegramProfileModel)e).ProfileId == senderId);

        if (profile is null)
        {
            Line(messages.Value.ProfileNotFound);
            _ = SendResponseAsync();
            return;
        }

        if (args is null or { Count: <= 0 })
        {
            Lines(messages.Value.Help);
            Line(messages.Value.CurrentFilters);
            UserSettingsModel? settings = profile.Settings;
            if (settings is null 
                or { EventFilter: null } 
                or { EventFilter.Length: <= 0 })
            {
                Line(messages.Value.NoFilter);
                AppendButton(messages.Value.NewFilterButton);
                _ = SendResponseAsync();
                return;
            }
            AppendButton(messages.Value.ReplaceFilterButton);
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
        
        UserSettingsModel? settingsModel = profile.Settings;

        if (settingsModel is null)
        {
            var newSettings = new UserSettingsModel
            {
                Id = Guid.NewGuid(),
                Profiles = [profile],
                IsSubscribed = true,
                EventFilter = eventFilters.ToArray()
            };
            ctx.UserSettings.Add(newSettings);
            profile.SettingsId = newSettings.Id;
            ctx.Profile.Update(profile);
        }
        else
        {
            settingsModel.EventFilter = eventFilters.ToArray();
            ctx.UserSettings.Update(settingsModel);
        }
        
        await ctx.SaveChangesAsync();
        
        Line(messages.Value.Successfully);

        foreach (var filterSuccessfullyAppliedButton in messages.Value.FilterSuccessfullyAppliedButton)
        {
            AppendButton(filterSuccessfullyAppliedButton);
        }
        
        await FlushAsync();
    }
}