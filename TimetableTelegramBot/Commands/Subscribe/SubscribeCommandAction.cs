using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using TimetableTelegramBot.Backend;
using TimetableTelegramBot.Contexts;
using TimetableTelegramBot.Model;
using TimetableTelegramBot.Model.Filter;
using TimetableTelegramBot.Telegram;

namespace TimetableTelegramBot.Commands.Subscribe;

public class SubscribeCommandAction(
    ILogger<SubscribeCommandAction> logger,
    UserContext ctx,
    SubscribeCommandInfo commandInfo,
    IBackendResponseCache cache,
    IOptions<Messages> messages,
    TgBotHolder tg
) : ICommandAction
{
    public async Task ExecuteAsync(Message message, UpdateType updateType)
    {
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
            tg.Client.SendTextMessageAsync(message.Chat, messages.Value.Commands.Subscribe.IncorrectArguments);
            return;
        }

        if (args is null)
        {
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
                        await tg.Client.SendTextMessageAsync(message.Chat, messages.Value.Commands.Subscribe.GroupNotFound);
                        return;
                    }
                    
                    eventFilters.Add(new EventFilterByLesson(Role.Student, group.Id));
                    break;
                case "teacher":
                    var teacher = cache.Teachers.FirstOrDefault(e => e.Name.Contains(keyPair.Value));
                    if (teacher is null)
                    {
                        await tg.Client.SendTextMessageAsync(message.Chat, messages.Value.Commands.Subscribe.TeacherNotFound);
                        return;
                    }
                    
                    eventFilters.Add(new EventFilterByLesson(Role.Teacher, teacher.Id));
                    break;
                case "room":
                    var room = cache.Rooms.FirstOrDefault(e => e.Name == keyPair.Value);
                    if (room is null)
                    {
                        await tg.Client.SendTextMessageAsync(message.Chat, messages.Value.Commands.Subscribe.RoomNotFound);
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
        
        ctx.SaveChangesAsync();
        
        await tg.Client.SendTextMessageAsync(message.Chat, messages.Value.Commands.Subscribe.Successfully);
    }
}