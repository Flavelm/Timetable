using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimetableDto.Hook;
using TimetableHookApi.Client;
using TimetableHookApi.Client.Filter;
using TimetableHookApi.DtoMapping;
using TimetableHookApi.Models;
using TimetableHookApi.Models.Timetable;
using TimetableHookApi.Services;

namespace TimetableHookApi.Controllers;

[ApiController]
[Route("[controller]")]
[Produces("application/json")]
[Authorize("ApiToken")]
public class TimetableController(ILogger<TimetableController> logger, IChangeCollector collector) : ControllerBase
{
    [HttpPost("Timetable")]
    public IActionResult PostTimetable([FromBody] TimetableFilterDto? filterDto)
    {
        IEnumerable<LessonModel> timetable = collector.Timetable.AsEnumerable();
        TimetableClientFilter? filter;
        try
        { filter = filterDto is not null ? TimetableClientFilter.FromDto(filterDto) : null; }
        catch 
        { return BadRequest(); }
        if (filter != null)
        {
            DateRangeModel dateRange = new DateRangeModel(filter.Week.StartWeek, filter.Week.EndWeek);
            timetable = timetable.Where(
                e => dateRange.IsInRange(e.Date)
                     && e.GroupId == filter.GroupId
                     || e.TeacherId is { } && e.TeacherId == filter.TeacherId
                     || e.RoomId is { } && e.RoomId == filter.RoomId);
        }
        var result = timetable.Select(e => e.ToDto()).ToList();
        logger.LogDebug("Send lesson count: {}", result.Count);
        return Ok(result); //Тут тот же вопрос, что и в patch
    }
    
    [HttpGet("Timetable")]
    public IActionResult GetTimetable()
    {
        var result = collector.Timetable.Select(e => e.ToDto()).ToList();
        logger.LogDebug("Send lesson count: {}", result.Count);
        return Ok(result);
    }
    
    [HttpPatch("Timetable")]
    public async Task<IActionResult> PatchTimetable(
        [FromBody] TimetableFilterDto filterDto,
        [FromServices] IChangeCollector collector,
        [FromServices] IHookClient client)
    {
        var filter = TimetableClientFilter.FromDto(filterDto);
        
        try { filter.Validate(); }
        catch { return BadRequest(); }

        using CancellationTokenSource ct = new();
        
        var result = await collector.CollectChanges(filter, ct.Token);
        
        await client.SendChanges(result.ToArray(), ct.Token).WaitAsync(ct.Token); //А не много ли себе позволяет контроллер? Хотя... В целом то работает
        
        return Ok(result.Select(e => e.ToDto()));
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