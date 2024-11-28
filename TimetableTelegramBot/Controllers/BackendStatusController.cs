using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using TimetableDto.Backend;
using TimetableTelegramBot.Options;
using TimetableTelegramBot.Telegram;

namespace TimetableTelegramBot.Controllers;

[ApiController]
[Route("[controller]")]
[Produces("application/json")]
[Authorize("ApiToken")]
public class BackendStatusController(IOptions<SecretOptions> secretOptions, IConfiguration configuration, ITelegramBotClient telegramBot) : ControllerBase
{
    [HttpPost]
    public IActionResult Post([FromBody] BackendStatusDto status)
    {
        var admin = secretOptions.Value.Admin;
        foreach (var adminId in admin)
        {
            telegramBot.SendTextMessageAsync(chatId: adminId, text: configuration[$"Messages:Backend:{status.Status}"]);
        }
        
        return Ok(status);
    }
}