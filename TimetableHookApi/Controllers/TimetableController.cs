using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimetableHookApi.Collector;

namespace TimetableHookApi.Controllers;

[ApiController]
[Route("[controller]")]
[Produces("application/json")]
[Authorize("ApiToken")]
public class TimetableController(ILogger<TimetableController> logger, IChangeCollector collector) : ControllerBase
{
    [HttpGet("Timetable")]
    public IActionResult GetTimetable()
    {
        var timetable = collector.Timetable;
        logger.LogDebug("Lessons count: {}", timetable.Count);
        return Ok(timetable);
    }
    
    [HttpGet("Groups")]
    public IActionResult GetGroups()
    {
        var roc = collector.Groups;
        logger.LogDebug("Groups count: {}", roc.Count);
        return Ok(roc);
    }
    
    [HttpGet("Teachers")]
    public IActionResult GetTeachers()
    {
        var roc = collector.Teachers;
        logger.LogDebug("Teachers count: {}", roc.Count);
        return Ok(roc);
    }

    [HttpGet("Rooms")]
    public IActionResult GetRooms()
    {
        var roc = collector.Rooms;
        logger.LogDebug("Teachers count: {}", roc.Count);
        return Ok(roc);
    }

    [HttpGet("Weeks")]
    public IActionResult GetWeeks()
    {
        var roc = collector.Weeks;
        logger.LogDebug("Teachers count: {}", roc.Count);
        return Ok(roc);
    }
}