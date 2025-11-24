using Dto.Timetable;
using Lesson.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lesson.Controllers;

[ApiController]
[Route("[controller]")]
[Produces("application/json")]
public class LessonController(ILessonService lessonService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] List<LessonDto?>? lessonsDto)
    {
        if (lessonsDto == null || lessonsDto.Any(e => e == null))
            return BadRequest("Lesson in list cannot be empty");

        var created = await lessonService.CreateBulkAsync(lessonsDto!);
        return Ok(created);
    }
    
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] LessonQueryDto? queryDto)
    {
        try
        {
            var result = await lessonService.GetBy(queryDto);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError("query", ex.Message);
            return ValidationProblem(ModelState);
        }
    }

    [HttpDelete]
    public async Task<IActionResult> Delete([FromBody] IEnumerable<Guid> ids)
    {
        if (ids == null || !ids.Any())
            return BadRequest("At least one id must be provided.");

        await lessonService.DeleteLessonsBy(ids);
        return NoContent();
    }
}
