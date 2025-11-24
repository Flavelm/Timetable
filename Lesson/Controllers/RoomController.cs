using Dto.Timetable;
using Lesson.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lesson.Controllers;

[ApiController]
[Route("[controller]")]
[Produces("application/json")]
public class RoomController(IRoomService repository) : ControllerBase
{
    /// <summary>
    /// Get all rooms or a subset by ids
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery(Name = "id")] List<Guid>? ids)
    {
        IEnumerable<RoomDto> rooms;

        if (ids == null || !ids.Any())
        {
            rooms = await repository.GetAllAsync();
        }
        else
        {
            rooms = await repository.GetByIdsAsync(ids);
        }

        return Ok(rooms);
    }

    /// <summary>
    /// Create multiple rooms
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] List<RoomDto> dtos)
    {
        if (dtos == null || !dtos.Any())
            return BadRequest("No rooms provided.");

        var created = await repository.CreateBulkAsync(dtos);

        if (!created.Any())
            return BadRequest("No rooms were created.");

        return Ok(created);
    }

    /// <summary>
    /// Delete multiple rooms
    /// </summary>
    [HttpDelete]
    public async Task<IActionResult> Delete([FromBody] List<Guid> ids)
    {
        if (ids == null || !ids.Any())
            return BadRequest("No IDs provided.");

        var deletedCount = await repository.DeleteBulkAsync(ids);

        if (deletedCount == 0)
            return NotFound("No rooms were found to delete.");

        return NoContent();
    }
}
