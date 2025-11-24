using Dto.Timetable;
using Lesson.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lesson.Controllers;

[ApiController]
[Route("[controller]")]
[Produces("application/json")]
public class GroupController(IGroupService repository) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery(Name = "id")] Guid[]? ids)
    {
        try
        {
            if (ids is null || ids.Length == 0)
            {
                var allGroups = await repository.GetAllAsync();
                return Ok(allGroups);
            }

            var groups = await repository.GetByIdsAsync(ids);
            if (!groups.Any())
                return NotFound(new { message = "No groups found for provided ids" });

            return Ok(groups);
        }
        catch (Exception ex)
        {
            return Problem($"Unexpected error occurred: {ex.Message}");
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] List<GroupDto> dtos)
    {
        if (dtos == null || dtos.Count == 0)
            return BadRequest(new { message = "Request body must contain at least one group" });

        try
        {
            var created = await repository.CreateBulkAsync(dtos);
            if (!created.Any())
                return Problem("No groups were created");

            return Ok(created);
        }
        catch (Exception ex)
        {
            return Problem($"Failed to create groups: {ex.Message}");
        }
    }

    [HttpDelete]
    public async Task<IActionResult> Delete([FromBody] Guid[] ids)
    {
        if (ids == null || ids.Length == 0)
            return BadRequest(new { message = "Request body must contain at least one id" });

        try
        {
            var deletedAny = await repository.DeleteBulkAsync(ids);
            return deletedAny > 0
                ? NoContent()
                : NotFound(new { message = "No groups found for provided ids" });
        }
        catch (Exception ex)
        {
            return Problem($"Failed to delete groups: {ex.Message}");
        }
    }
}
