using Dto.Timetable;
using Microsoft.AspNetCore.Mvc;
using Time.Model.Lesson;
using Time.Model.Mapper;
using Time.Service;

namespace Time.Controllers;

[ApiController]
[Route("[controller]")]
[Produces("application/json")]
public class TimeController(
    ILogger<TimeController> logger,
    IMapper<LessonDto, LessonModel> lessonMapper,
    ILessonTimeService timeService, 
    ILessonTimeCache cache) //Запрашивает две инекции кэша, но зачем?
    : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult> Get(Guid id)
    {
        if (id == Guid.Empty)
        {
            ModelState.AddModelError("id", "Lesson Id must be a valid GUID");
            return ValidationProblem(ModelState);
        }

        try
        {
            var result = await cache.GetTimeAsStringAsync(id);
            if (result == null)
                return NotFound(new { error = "Lesson time not found" });

            return Content(result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while retrieving lesson time");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] LessonDto? lessonDto)
    {
        try
        {
            var result = await timeService.GetTimeAsync(lessonMapper.Convert(lessonDto!));
            if (result == null)
                return NotFound(new { error = "Lesson time not found" });
            
            return Ok(result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while processing lesson time");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpDelete]
    public async Task<IActionResult> Delete([FromBody] List<Guid>? ids)
    {
        if (ids == null || ids.Count == 0)
        {
            ModelState.AddModelError(nameof(ids), "The list of IDs cannot be null or empty");
        }
        else if (ids.Any(id => id == Guid.Empty))
        {
            ModelState.AddModelError(nameof(ids), "All IDs must be valid GUIDs");
        }

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        try
        {
            await cache.ClearTimeAsync(ids!.ToArray());
            return NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while deleting lesson times");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }
}