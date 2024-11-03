using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TimetableDto.Hook;
using TimetableTelegramBot.Model;

namespace TimetableTelegramBot.Controllers;

[ApiController]
[Route("[controller]")]
[Produces("application/json")]
public class TimetableController(ILogger<TimetableController> logger, UserSettingsModel ctx) : ControllerBase
{
    [HttpPost("{hookId}")]
    public IActionResult Post(string hookId, [FromBody] IUpdate update)
    {
        return Ok();
    }
}