using Microsoft.AspNetCore.Mvc;
using Time.Service;

namespace Time.Controllers;

[ApiController]
[Route("[controller]")]
public class ScriptController(
    ILogger<ScriptController> logger,
    IScriptProvider scriptProvider)
    : ControllerBase
{
    [HttpPatch]
    public async Task<IActionResult> Patch()
    {
        logger.LogInformation("Updating script");
        await scriptProvider.TryUpdateScriptAsync();
        return Ok();
    }
}