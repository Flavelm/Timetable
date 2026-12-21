using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Telegram.Bot.Types;
using TimetableTelegramBot.Telegram;

namespace TimetableTelegramBot.Controllers;

[ApiController]
[Route("[controller]")]
[Produces("application/json")]
[AllowAnonymous]
public class TelegramController(
    TelegramMessageHandler handler,
    TelegramTokenHolder holder
    ) : ControllerBase
{
    [HttpPost("update")]
    [AllowAnonymous]
    public async Task<IActionResult> HandleUpdate(
        [FromHeader(Name = "X-Telegram-Bot-Api-Secret-Token")] string token,
        [FromBody] Update update)
    {
        if (!holder.Validate(token))
            return Unauthorized();      
        
        await handler.OnUpdateAsync(update);

        return Ok();
    }
}
