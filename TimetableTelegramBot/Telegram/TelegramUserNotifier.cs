using System.Diagnostics;
using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using TimetableDto.Hook;
using TimetableDto.Timetable;
using TimetableTelegramBot.Contexts;
using TimetableTelegramBot.Model;
using TimetableTelegramBot.Options;
using TimetableTelegramBot.Services;
using TimetableTelegramBot.Services.MessageBuilder;

namespace TimetableTelegramBot.Telegram;

public class TelegramUserNotifier(
    ILogger<TelegramUserNotifier> logger,
    IConfiguration configuration,
    IOptions<SecretOptions> secretOptions,
    IOptions<Messages> messages,
    ITelegramBotClient telegramBot,
    IServiceScopeFactory scopeFactory
    ) : IExceptionReport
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
        
        if (dlist is  { Added.Count: <= 0, Removed.Count: <= 0 })
        {
            logger.LogInformation("No one to notify");
            return;
        }

        Stopwatch stopwatch = new Stopwatch();
        stopwatch.Start();

        List<UserSettingsModel> userSettingsModels;
        using (IServiceScope scope = scopeFactory.CreateScope())
        {
            await using (var userCtx = scope.ServiceProvider.GetRequiredService<UserContext>())
            {
                userSettingsModels =  userCtx.UserSettings
                    .AsQueryable()
                    .Where(e => e.IsSubscribed)
                    .Where(e => e.EventFilter != null)
                    .Include(e
                        => e.Profiles.Where(profileModel
                            => profileModel.Type == ProfileType.Telegram))
                    .ToList();
            }
        }
        
        //Интересно, насколько дорого хранить эти ссылки?
        //long - UserId
        Dictionary<long, DifferenceList<ITimetableDto>> updates = [];

        foreach (var userSettings in userSettingsModels)
        {
            DifferenceList<ITimetableDto> userDifferenceList;
            foreach (var profile in userSettings.Profiles
                         .Where(e => e is TelegramProfileModel { Type: ProfileType.Telegram })
                         .Select(e => (TelegramProfileModel)e))
            {
                if (updates.TryGetValue(profile.ProfileId, out var differenceList))
                    userDifferenceList = differenceList;
                else
                    updates[profile.ProfileId] = userDifferenceList = new DifferenceList<ITimetableDto>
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
        }

        updates = updates
            .Where(e => e.Value is not { Added.Count: <= 0, Removed.Count: <= 0 })
            .ToDictionary(e => e.Key, e => e.Value);
       
        logger.LogInformation("Notification {} users", updates.Count);

        HashSet<string> groups = new HashSet<string>();
        HashSet<long> users = new HashSet<long>();

        HashSet<long> deleteUsers = new HashSet<long>();

        foreach (var userRelatedUpdate in updates)
        {
            if (userRelatedUpdate.Value is { Added.Count: <= 0, Removed.Count: <= 0 })
                continue;
            
            StringBuilder text = new StringBuilder();

            users.Add(userRelatedUpdate.Key);
            
            switch (userRelatedUpdate.Value)
            {
                case { Type: DtoType.Timetable } differenceList:
                    List<TimetableLessonDto> added = differenceList.Cast<TimetableLessonDto>().Added;
                    List<TimetableLessonDto> removed = differenceList.Cast<TimetableLessonDto>().Removed;
                    //<From To>
                    Dictionary<TimetableLessonDto, TimetableLessonDto?> replaced = added
                            .Select(AsKeyValuePair)
                            .Where(e => e.Value != default)
                            .ToDictionary(e => e.Key, e => e.Value);

                    DateOnly minDate = added.Concat(removed)
                        .Select(e => 
                            DateOnly.ParseExact(e.Date, "O", CultureInfo.InvariantCulture))
                        .Aggregate((current, next) => next < current ? next : current);
                    DateOnly maxDate = added.Concat(removed)
                        .Select(e => 
                            DateOnly.ParseExact(e.Date, "O", CultureInfo.InvariantCulture))
                        .Aggregate((current, next) => next > current ? next : current);

                    List<TimetableLessonDto> merge = added.Concat(removed).ToList();
                    
                    foreach (var currentDate in GetDates(minDate, maxDate))
                    {
                        if (merge.FirstOrDefault(e => DateOnly.ParseExact(e.Date, "O", CultureInfo.InvariantCulture) == currentDate) == null)
                            continue;
                        text.AppendFormat(messages.Value.Broadcast.DateHeader, currentDate.ToString("M"));
                        
                        foreach (var timetableDto in replaced.Where(e => 
                                     DateOnly.ParseExact(e.Value.Date, "O", CultureInfo.InvariantCulture) == currentDate))
                        {
                            if (timetableDto.Value is null)
                                continue;
                            text.AppendFormat(messages.Value.Broadcast.Lesson.Replaced, 
                                timetableDto.Key.OrdinalNumber,
                                timetableDto.Key.SubjectName);
                            groups.Add(timetableDto.Key.GroupName);
                        }
                        
                        foreach (var timetableDto in added.Where(e => 
                                     DateOnly.ParseExact(e.Date, "O", CultureInfo.InvariantCulture) == currentDate))
                        {
                            if (replaced.ContainsKey(timetableDto) || replaced.ContainsValue(timetableDto))
                                continue;
                            text.AppendFormat(messages.Value.Broadcast.Lesson.Added,
                                    timetableDto.OrdinalNumber,
                                    timetableDto.SubjectName
                                );
                            groups.Add(timetableDto.GroupName);
                        }

                        foreach (var timetableDto in removed.Where(e => 
                                     DateOnly.ParseExact(e.Date, "O", CultureInfo.InvariantCulture) == currentDate))
                        {
                            if (replaced.ContainsKey(timetableDto) || replaced.ContainsValue(timetableDto))
                                continue;
                            text.AppendFormat(messages.Value.Broadcast.Lesson.Removed,
                                timetableDto.OrdinalNumber,
                                timetableDto.SubjectName
                                );
                            groups.Add(timetableDto.GroupName);
                        }

                        text.AppendFormat(messages.Value.Broadcast.DateFooter);
                    }
                    
                    break;
                
                    KeyValuePair<TimetableLessonDto, TimetableLessonDto?> AsKeyValuePair(TimetableLessonDto e)
                    {
                        return new KeyValuePair<TimetableLessonDto, TimetableLessonDto?>(e, removed.FirstOrDefault(i =>
                            i.GroupName == e.GroupName
                            && i.OrdinalNumber == e.OrdinalNumber
                            && i.Date == e.Date));
                    }
                case { Type: not DtoType.Timetable } differenceList:
                    //TODO
                    break;
                default:
                    throw new NotSupportedException("Unsupported type of IUpdate");
            }

            text.AppendLine(messages.Value.Broadcast.NotificationFooter);

            try
            {
                await telegramBot.SendMessage(userRelatedUpdate.Key, text.ToString());
            }
            catch (Exception exception0)
            {
                logger.LogError(exception0, "Error while sending changes: {}", text.ToString());
                
                IConfigurationSection section = configuration.GetSection("Model:Format:ExceptionModel");
                
                var formatter = new ModelFormatter(configuration);
                string messageModel =
                    formatter.BuildModel(
                        new ExceptionModel(exception0),
                        section.Get<ModelFormatOptions>()!
                    );

                if (exception0 is ApiRequestException requestEx
                    && (requestEx.Message.Contains("bot was blocked by the user")
                        || requestEx.Message.Contains("user is deactivated")))
                {
                    users.Remove(userRelatedUpdate.Key);
                    deleteUsers.Add(userRelatedUpdate.Key);
                }

                try
                {
                    await NotifyAdminsAsync(messageModel);
                }
                catch (Exception exception1)
                {
                    logger.LogError(exception1, "Ну что же, пиздец получается");
                }
            }
            
        }

        if (deleteUsers.Count > 0)
        {
            using (IServiceScope scope = scopeFactory.CreateScope())
            {
                await using (var userCtx = scope.ServiceProvider.GetRequiredService<UserContext>())
                {
                    var deleteProfiles = userCtx.Profile
                        .OfType<TelegramProfileModel>()
                        .Where(m => deleteUsers.Contains(m.ProfileId))
                        .Include(m => m.Settings);
                    userCtx.Profile.RemoveRange(deleteProfiles);
                    userCtx.UserSettings.RemoveRange(deleteProfiles.Where(e => e.Settings != null).ToList().Select(e => e.Settings));
                    await userCtx.SaveChangesAsync();
                }
            }

            await NotifyAdminsAsync($"Deleted users ({deleteUsers.Count}): {string.Join(' ', deleteUsers)}");
        }
        
        logger.LogInformation("Notified users ({})", users.Count);
        logger.LogInformation("Notified groups ({})", groups.Count);
        stopwatch.Stop();
        await NotifyAdminsAsync(
            $"{users.Count} ({groups.Count} groups) messages sent in {stopwatch.ElapsedMilliseconds}ms\n{string.Join(',', groups)}");
    }

    public async Task NotifyUsersAsync(long[] telegramIds, string text)
    {
        foreach (var id in telegramIds)
        {
            await telegramBot.SendMessage(chatId: id, text: text);
        }
    }
    
    public async Task NotifyAdminsAsync(string messageText)
    {
        await NotifyUsersAsync(secretOptions.Value.Admin, messageText);
    }

    public void UnhandledException(object obj, UnhandledExceptionEventArgs eventArgs)
    {
        IConfigurationSection section = configuration.GetSection("Model:Format:ExceptionModel");

        Task task = null;
        if (eventArgs.ExceptionObject is Exception exception)
        {
            var formatter = new ModelFormatter(configuration);
            string messageModel =
                formatter.BuildModel(
                    new ExceptionModel(exception),
                    section.Get<ModelFormatOptions>()!
                );
            task = NotifyAdminsAsync(messageModel);
        }
        else
        {
            task = NotifyAdminsAsync(messages.Value.InternalError);
        }

        try
        {
            task.Wait();
        }
        catch (Exception e)
        {
            logger.LogError(e, "Fatal! Cannot report to admins...");
            Environment.Exit(127);
        }
    }

    public async Task Report(object exception)
    {
        try
        {
           UnhandledException(exception, new UnhandledExceptionEventArgs(exception, false));
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }
    
    private IEnumerable<DateOnly> GetDates(DateOnly start, DateOnly end)
    {
        for (var date = start; date <= end; date = date.AddDays(1))
        {
            yield return date;
        }
    }
}