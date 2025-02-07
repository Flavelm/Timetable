using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimetableHookApi.Client.Filter;
using TimetableHookApi.DtoMapping;
using TimetableHookApi.Services;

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
        var timetable = collector.Timetable.Select(e => e.ToDto()).ToList();
        logger.LogDebug("Lessons count: {}", timetable.Count);
        return Ok(timetable);
    }
    
    [HttpPatch("Timetable")]
    public IActionResult PatchTimetable([FromBody] TimetableClientFilter filter, [FromServices] IChangeCollector collector)
    {
        try { filter.Validate(); }
        catch { return BadRequest(); }

        collector.CollectChanges(filter, CancellationToken.None);
        return Ok();
    }
    
    [HttpGet("Groups")]
    public IActionResult GetGroups()
    {
        var roc = collector.Groups.Select(e => e.ToDto()).ToList();
        logger.LogDebug("Groups count: {}", roc.Count);
        return Ok(roc);
    }
    
    [HttpGet("Teachers")]
    public IActionResult GetTeachers()
    {
        var roc = collector.Teachers.Select(e => e.ToDto()).ToList();
        logger.LogDebug("Teachers count: {}", roc.Count);
        return Ok(roc);
    }

    [HttpGet("Rooms")]
    public IActionResult GetRooms()
    {
        var roc = collector.Rooms.Select(e => e.ToDto()).ToList();
        logger.LogDebug("Rooms count: {}", roc.Count);
        return Ok(roc);
    }

    [HttpGet("Weeks")]
    public IActionResult GetWeeks()
    {
        var roc = collector.Weeks.Select(e => e.ToDto()).ToList();
        logger.LogDebug("Weeks count: {}", roc.Count);
        return Ok(roc);
    }
}