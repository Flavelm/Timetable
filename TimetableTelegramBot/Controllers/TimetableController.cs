using System;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TimetableDto.Hook;
using TimetableTelegramBot.Backend;
using TimetableTelegramBot.Telegram;

namespace TimetableTelegramBot.Controllers;

[ApiController]
[Route("[controller]")]
[Produces("application/json")]
public class TimetableController(
    ILogger<TimetableController> logger,
    IBackendResponseCache refresher,
    IConfiguration configuration,
    TelegramUserNotifier notifier) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] IUpdate update)
    {
        logger.LogInformation("Received update {}", update.Type);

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
            logger.LogInformation("Saving dump to {}", fileName);
        }
        
        await notifier.NotifyAboutUpdateAsync(update);

        await refresher.RefreshCacheAsync(default);
        
        return Ok();
    }
}