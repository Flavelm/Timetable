using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimetableHookApi.Services;

namespace TimetableHookApi.Controllers;

[ApiController]
[Route("[controller]")]
[Produces("application/json")]
public class HealthController(StatusReport statusReport) : ControllerBase
{
    [HttpGet]
    [Authorize("ApiToken")]
    public IActionResult Get()
    {
        return Ok(statusReport.Status);
    }
}