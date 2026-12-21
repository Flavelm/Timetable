using System.Collections.ObjectModel;
using System.Diagnostics;
using Dto.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Dto.Delta;
using Dto.Timetable;
using TimetableTelegramBot.Contexts;
using TimetableTelegramBot.Model;
using TimetableTelegramBot.Model.Filter;
using TimetableTelegramBot.Options;
using TimetableTelegramBot.Services;
using IFilter = TimetableTelegramBot.Model.Filter.IFilter;

namespace TimetableTelegramBot.Action.Commands.CommandActions;

public class FilterCommandAction(
    ILogger<FilterCommandAction> logger,
    UserContext ctx,
    [FromKeyedServices($"{nameof(FilterCommandAction)}_command")] CommandInfo commandInfo,
    ITimetableCache cache,
    IOptions<FilterCommandMessages> messages,
    IOptions<Messages> gMessages,
    ITelegramBotClient tg
) : PlainTextCommandAction(tg, commandInfo)
{
    private readonly Dictionary<LessonRole, string> _messageByRole = new(
        new Dictionary<LessonRole, string>
        {
            { LessonRole.Student, messages.Value.FilterByGroup },
            { LessonRole.Teacher, messages.Value.FilterByTeacher },
            { LessonRole.Room, messages.Value.FilterByRoom }
        });
    
    private readonly ReadOnlyDictionary<LessonRole, string> _messageNotFoundByRole = new(
        new Dictionary<LessonRole, string>
        {
            { LessonRole.Student, messages.Value.GroupNotFound },
            { LessonRole.Teacher, messages.Value.TeacherNotFound },
            { LessonRole.Room, messages.Value.RoomNotFound }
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

    private string FilterToName(FilterByRole filterByLesson)
    {
        switch (filterByLesson.Role)
        {
            case LessonRole.Student:
                var group = cache.Groups.FirstOrDefault(e => e.Id == filterByLesson.RoleId);
                return group?.Name ?? filterByLesson.RoleId.ToString();
            case LessonRole.Teacher:
                var teacher = cache.Teachers.FirstOrDefault(e => e.Id == filterByLesson.RoleId);
                return teacher?.Name ?? filterByLesson.RoleId.ToString();
            case LessonRole.Room:
                var room = cache.Rooms.FirstOrDefault(e => e.Id == filterByLesson.RoleId);
                return room?.Name ?? filterByLesson.RoleId.ToString();
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    private FilterByRole? NameToFilter(LessonRole role, string name)
    {
        INameable? dto = null;

        switch (role)
        {
            case LessonRole.Student: dto = cache.Groups.FirstOrDefault(e => e.Name == name); break;
            case LessonRole.Teacher: dto = cache.Teachers.FirstOrDefault(e => e.Name.Contains(name)); break;
            case LessonRole.Room: dto = cache.Rooms.FirstOrDefault(e => e.Name == name); break;
        }

        return dto is null ? null : new FilterByRole(role, dto.Id);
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
                    case FilterByRole eventFilter:
                        Line(string.Format(_messageByRole[eventFilter.Role], FilterToName(eventFilter)));
                        break;
                    case FilterByMeta eventFilter:
                        Line(_messageByMeta[eventFilter.Type]);
                        break;
                }
            }
            _ = SendResponseAsync();
            return;
        }
        
        List<IFilter> eventFilters = new List<IFilter>(3);

        foreach (var keyPair in args)
        {
            LessonRole? role = null;
            
            switch (keyPair.Key)
            { 
                case "group": role = LessonRole.Student; break; 
                case "teacher": role = LessonRole.Teacher; break;
                case "room": role = LessonRole.Room; break;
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
