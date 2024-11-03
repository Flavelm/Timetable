using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TimetableDto.Hook;
using TimetableTelegramBot.Telegram;

namespace TimetableTelegramBot.Controllers;

[ApiController]
[Route("[controller]")]
[Produces("application/json")]
public class TimetableController(ILogger<TimetableController> logger, TelegramUserNotifier notifier) : ControllerBase
{
    [HttpPost]
    public IActionResult Post([FromBody] IUpdate update)
    {
        logger.LogInformation("Received update {}", update.Type);

        _ = notifier.NotifyAboutUpdateAsync(update);
        
        return Ok();
    }
}