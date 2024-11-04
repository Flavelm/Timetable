using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using TimetableDto.Hook;
using TimetableDto.Timetable;
using TimetableTelegramBot.Contexts;
using TimetableTelegramBot.Model;

namespace TimetableTelegramBot.Telegram;

public class TelegramUserNotifier(
    IOptions<SecretOptions> secretOptions, 
    IOptions<Messages> messages,
    ITelegramBotClient telegramBot,
    IServiceScopeFactory scopeFactory
    )
{
    public async Task NotifyAboutUpdateAsync(IUpdate update)
    {
        DifferenceList<ITimetableDto> dlist;

        switch (update)
        {
            case DifferenceList<TimetableLessonDto> { Type: DtoType.Timetable } differenceList:
                dlist = differenceList.Cast<ITimetableDto>();
                break;
            case DifferenceList<GroupDto> { Type: DtoType.Group } differenceList:
                dlist = differenceList.Cast<ITimetableDto>();
                break;
            case DifferenceList<TeacherDto> { Type: DtoType.Teacher } differenceList:
                dlist = differenceList.Cast<ITimetableDto>();
                break;
            case DifferenceList<RoomDto> { Type: DtoType.Room } differenceList:
                dlist = differenceList.Cast<ITimetableDto>();
                break;
            case DifferenceList<WeekDto> { Type: DtoType.Week } differenceList:
                dlist = differenceList.Cast<ITimetableDto>();
                break;
            default:
                throw new NotSupportedException("Unsupported type of IUpdate");
        }

        List<UserSettingsModel> userSettingsModels = [];
        using (IServiceScope scope = scopeFactory.CreateScope())
        {
            userSettingsModels = scope.ServiceProvider.GetRequiredService<UserContext>().UserSettings
                .AsQueryable()
                .Where(e => e.EventFilter != null)
                .ToList();
        }
        
        
        //Интересно, насколько дорого хранить эти ссылки?
        //long - UserId
        Dictionary<long, DifferenceList<ITimetableDto>> updates = [];

        foreach (var userSettings in userSettingsModels)
        {
            DifferenceList<ITimetableDto> userDifferenceList;
            if (updates.TryGetValue(userSettings.TelegramId, out var differenceList))
                userDifferenceList = differenceList;
            else
                updates[userSettings.TelegramId] = userDifferenceList = new DifferenceList<ITimetableDto>
                {
                    Type = dlist.Type,
                    Added = [],
                    Removed = []
                };
            foreach (var filter in userSettings.EventFilter)
            {
                userDifferenceList.Added.AddRange(dlist.Added.Where(filter.Filter));
                userDifferenceList.Removed.AddRange(dlist.Removed.Where(filter.Filter));
            }
        }

        foreach (var userRelatedUpdate in updates)
        {
            StringBuilder text = new StringBuilder();
            
            switch (userRelatedUpdate.Value)
            {
                case { Type: DtoType.Timetable } differenceList:
                    foreach (var timetableDto in differenceList.Cast<TimetableLessonDto>().Removed)
                        text.AppendFormat(
                            string.Join('\n', messages.Value.Broadcast.Lesson.Removed),
                            timetableDto.SubjectName,
                            timetableDto.Date,
                            timetableDto.OrdinalNumber);
                    foreach (var timetableDto in differenceList.Cast<TimetableLessonDto>().Added)
                        text.AppendFormat(
                            string.Join('\n', messages.Value.Broadcast.Lesson.Added),
                            timetableDto.SubjectName,
                            timetableDto.OrdinalNumber,
                            timetableDto.Date);
                    break;
                case { Type: not DtoType.Timetable } differenceList:
                    //TODO
                    break;
                default:
                    throw new NotSupportedException("Unsupported type of IUpdate");
            }
            
            await telegramBot.SendTextMessageAsync(userRelatedUpdate.Key, text.ToString());
        }
    }

    public async Task NotifyUsersAsync(long[] telegramIds, string text)
    {
        foreach (var id in telegramIds)
        {
            await telegramBot.SendTextMessageAsync(chatId: id, text: text);
        }
    }
    
    public async Task NotifyAdminsAsync(string messageText)
    {
        await NotifyUsersAsync(secretOptions.Value.Admin, messageText);
    }

    public void UnhandledException(object obj, UnhandledExceptionEventArgs e)
    {
        _ = NotifyAdminsAsync(string.Format(messages.Value.InternalErrorAdmin, e.ExceptionObject.GetType().Name));
    }
}