using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TimetableDto.Hook;
using TimetableDto.Timetable;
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
    public async Task<IActionResult> Post([FromBody] IUpdate update)
    {
        logger.LogInformation("Received update {}", update.Type);

        var writeTask = Task.Run(async () =>
        {
            if (configuration.GetValue<bool?>("SaveUpdateDumpToFile") is true)
            {
                if (!Directory.Exists("dumps"))
                    Directory.CreateDirectory("dumps");

                string fileName = $"dumps/{DateTime.Now:s}_{update.Type}";

                await using FileStream fileStream = System.IO.File.Open(fileName, FileMode.CreateNew);
                await JsonSerializer.SerializeAsync(fileStream, update, new JsonSerializerOptions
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
                logger.LogTrace("For the time service? {}", update.GetType().FullName);
                if (update is not { Type: DtoType.Timetable })
                    return;
                logger.LogInformation("Sending lessons to the time service");
                DifferenceList<TimetableLessonDto> lessonsUpdate = (DifferenceList<TimetableLessonDto>)update;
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
        
        await notifier.NotifyAboutUpdateAsync(update);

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