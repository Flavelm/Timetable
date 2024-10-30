using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimetableHookApi.Collector;

namespace TimetableHookApi.Controllers;

[ApiController]
[Route("[controller]")]
[Produces("application/json")]
public class TimetableController(ILogger<TimetableController> logger, IChangeCollector collector) : ControllerBase
{
    [HttpGet]
    [Authorize("ApiToken")]
    public IActionResult Post()
    {
        logger.LogInformation("Кол-во пар: {}", collector.Timetable.Count);
        return Ok(collector.Timetable);
    }
}