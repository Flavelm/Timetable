using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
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
    BackendCacheRefresher refresher,
    TelegramUserNotifier notifier) : ControllerBase
{
    [HttpPost]
    public IActionResult Post([FromBody] IUpdate update)
    {
        logger.LogInformation("Received update {}", update.Type);
        
        if (logger.IsEnabled(LogLevel.Debug))
            logger.LogDebug("Received update {}", JsonSerializer.Serialize(update));
        
        _ = notifier.NotifyAboutUpdateAsync(update);

        _ = refresher.RefreshCacheAsync(default);
        
        return Ok();
    }
}