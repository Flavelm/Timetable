using Dto.Converters;
using Dto.Timetable;
using Lesson.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lesson.Controllers;

[ApiController]
[Route("[controller]")]
[Produces("application/json")]
public class LessonController(ILessonService lessons) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] List<LessonDto?>? lessonsDto)
    {
        if (lessonsDto == null || lessonsDto.Any(e => e == null))
            return BadRequest("Lesson in list cannot be empty");

        var created = await lessons.AddLessons(lessonsDto!);
        return Ok(created);
    }
    
    [HttpGet]
    public async Task<IActionResult> Get( 
        [FromQuery(Name = "weeksCount")] int? weeksCount,
        [FromQuery(Name = "type")] DtoType? type, 
        [FromQuery(Name = "typeId")] int? id,
        [FromQuery(Name = "rangeStart")] DateOnly? startDate,
        [FromQuery(Name = "rangeEnd")] DateOnly? endDate,
        [FromQuery(Name = "date")] DateOnly? date,
        [FromQuery(Name = "dayOfWeek")] DayOfWeek? dayOfWeek,
        [FromQuery(Name = "offset")] TimeSpan? offset)
    { //TODO Refactor this god action (or not)
        if (weeksCount.HasValue)
        {
            if (weeksCount <= 0)
            {
                ModelState.AddModelError("weeksCount", "'weeksCount' must be greater than zero.");
                return BadRequest(ModelState);
            }

            var result = await lessons.TryGetByWeeksCount(weeksCount.Value);
            return Ok(result);
        }
        
        if (type.HasValue && id.HasValue && startDate.HasValue && endDate.HasValue)
        {
            if (startDate > endDate)
            {
                ModelState.AddModelError("range", "'startDate' cannot be later than 'endDate'.");
                return BadRequest(ModelState);
            }

            var result = await lessons.GetBy(type.Value, id.Value, startDate.Value, endDate.Value);
            return Ok(result);
        }
        
        if (startDate.HasValue && endDate.HasValue)
        {
            if (startDate > endDate)
            {
                ModelState.AddModelError("range", "'startDate' cannot be later than 'endDate'.");
                return BadRequest(ModelState);
            }

            var result = await lessons.GetBy(startDate.Value, endDate.Value);
            return Ok(result);
        }

        if (type.HasValue && id.HasValue)
        {
            if (dayOfWeek.HasValue)
            {
                var result = await lessons.GetBy(type.Value, id.Value, dayOfWeek.Value, offset);
                return Ok(result);
            }

            if (date.HasValue)
            {
                var result = await lessons.GetBy(type.Value, id.Value, date.Value, offset);
                return Ok(result);
            }
        }
        
        return Ok(await lessons.GetAll());
    }

    [HttpDelete]
    public async Task<IActionResult> Delete([FromBody] IEnumerable<Guid> ids)
    {
        await lessons.DeleteLessonsBy(ids);
        return NoContent();
    }
}