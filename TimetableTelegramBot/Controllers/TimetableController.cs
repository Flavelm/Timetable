using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using Dto.Converters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Dto.Delta;
using Dto.Timetable;
using TimetableTelegramBot.Client;
using TimetableTelegramBot.Model.Timetable;
using TimetableTelegramBot.Services;
using TimetableTelegramBot.Telegram;

namespace TimetableTelegramBot.Controllers;

[ApiController]
[Route("[controller]")]
[Produces("application/json")]
public class TimetableController(
    ILogger<TimetableController> logger,
    ILessonCache refresher,
    IConfiguration configuration,
    IExceptionReport report,
    TimeClient timeClient,
    TelegramUserNotifier notifier) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] JsonElement update)
    {
        var (sourceDifference, sourceDifferenceType) = DifferenceListParser.Parse(update);

        var difference = sourceDifference.Select<IDto>(e =>
        {
            switch (e)
            {
                case Dto.Source.GroupDto { Type: DtoType.SourceGroup } groupDto:
                    return SourceMappers.Group.Convert(groupDto);
                case Dto.Source.TeacherDto { Type: DtoType.SourceTeacher } teacherDto:
                    return SourceMappers.Teacher.Convert(teacherDto);
                case Dto.Source.RoomDto { Type: DtoType.SourceRoom } roomDto:
                    return SourceMappers.Room.Convert(roomDto);
                case Dto.Source.WeekDto { Type: DtoType.SourceWeek } weekDto:
                    return SourceMappers.Week.Convert(weekDto);
                case Dto.Source.LessonDto { Type: DtoType.SourceLesson } lessonDto:
                    return SourceMappers.Lesson.Convert(lessonDto);
                default:
                    logger.LogError("Unknown update type {}", e.Type);
                    notifier?.NotifyAdminsAsync(
                        $"Неведомая хрень с типом {e.GetType().Name} называющая себя {e.Type}");
                    throw new Exception($"Unknown update type {e.Type}");
            }
        });
        DtoType differenceType = difference.Added.Concat(difference.Removed).Select(e => e.Type).FirstOrDefault(DtoType.SourceLesson);
        logger.LogInformation("Received update {}", differenceType);

        var writeTask = Task.Run(async () =>
        {
            if (configuration.GetValue<bool?>("SaveUpdateDumpToFile") is true)
            {
                if (!Directory.Exists("dumps"))
                    Directory.CreateDirectory("dumps");

                string fileName = $"dumps/{DateTime.Now:s}_{differenceType}";
                
                if (difference is { Added.Count: <= 0 } or { Removed.Count: <= 0 })
                    return;
                
                await using FileStream fileStream = System.IO.File.Open(fileName, FileMode.CreateNew);
                await JsonSerializer.SerializeAsync(fileStream, difference, new JsonSerializerOptions
                {
                    Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic),
                    WriteIndented = true
                });
                byte[] newLine = Encoding.Unicode.GetBytes("\n");
                await fileStream.WriteAsync(newLine, 0, newLine.Length);
                logger.LogInformation("Saving dump to {}", fileName);
            }
        });

        try
        {
            await Task.Run(async () =>
            {
                logger.LogTrace("For the time service? {}", difference.GetType().FullName);
                if (differenceType != DtoType.Lesson)
                    return;
                logger.LogInformation("Sending lessons to the time service");
                DifferenceList<LessonDto> lessonsUpdate = difference.Cast<LessonDto>();
                if (lessonsUpdate is { Added.Count: <= 0, Removed.Count: <= 0 })
                    return;
                logger.LogTrace(
                    "Sending lessons to the time service: {0} added and {1} lessons",
                    lessonsUpdate.Added.Count,
                    lessonsUpdate.Removed.Count);
                List<Task> posts = new(lessonsUpdate.Added.Count);
                foreach (var lessonDto in lessonsUpdate.Added)
                    posts.Add(timeClient.PostTimeAsync(lessonDto));
                
                await timeClient.DeleteTime(lessonsUpdate.Removed);
                foreach (var post in posts)
                    await post;
            });
        }
        catch (Exception e)
        {
            logger.LogError(e, "Time service not available");
            await report.Report(e);
        }
        
        await refresher.RefreshCacheIfNeeded();
        
        await notifier.NotifyAboutUpdateAsync(difference.Cast<ITimetableDto>(), differenceType);

        try
        {
            await writeTask;
        }
        catch (Exception e)
        {
            logger.LogError(e, "Unable to write Update dump to disk");
            await report.Report(e);
        }
        
        return Ok();
    }
}
