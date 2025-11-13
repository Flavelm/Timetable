using Dto.Timetable;
using Lesson.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Lesson.Controllers;

[ApiController]
[Route("[controller]")]
[Produces("application/json")]
public class TeacherController(ITeacherService service) : ControllerBase
{
    /// <summary>
    /// Bulk insert teachers
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] IEnumerable<TeacherDto> dtos)
    {
        if (dtos is null || !dtos.Any())
            return BadRequest("Request body is empty.");

        var created = await service.CreateAsync(dtos);

        if (!created.Any())
            return Problem("No teachers were created.", statusCode: StatusCodes.Status500InternalServerError);

        return Ok(created);
    }

    /// <summary>
    /// Get all teachers or filter by ids
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery(Name = "id")] IEnumerable<Guid>? ids)
    {
        var teachers = await service.GetAsync(ids);

        if (!teachers.Any())
            return NotFound("No teachers found.");

        return Ok(teachers);
    }

    /// <summary>
    /// Bulk delete by ids from body
    /// </summary>
    [HttpDelete]
    public async Task<IActionResult> Delete([FromBody] IEnumerable<Guid> ids)
    {
        if (ids is null || !ids.Any())
            return BadRequest("Ids are required for bulk delete.");

        var deleted = await service.DeleteAsync(ids);

        if (!deleted)
            return NotFound("No teachers were deleted.");

        return NoContent();
    }
}
