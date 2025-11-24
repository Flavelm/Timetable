using Dto.Timetable;
using Lesson.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lesson.Controllers;

[ApiController]
[Route("[controller]")]
public class WeekController(IWeekService repository) : ControllerBase
{
    /// <summary>
    /// Bulk insert a set of weeks
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] IEnumerable<WeekDto> dtos)
    {
        if (dtos == null || !dtos.Any())
            return BadRequest("No items provided for insertion.");

        var resultList = new List<WeekDto>();
        foreach (var dto in dtos)
        {
            try
            {
                var created = await repository.CreateAsync(dto);
                resultList.Add(created);
            }
            catch (Exception ex)
            {
                // Log error here
                return StatusCode(500, $"Error inserting week: {ex.Message}");
            }
        }

        return resultList.Any() 
            ? Ok(resultList) 
            : BadRequest("No elements were processed.");
    }

    /// <summary>
    /// Get weeks by ids or all if no ids provided
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery(Name = "id")] List<Guid>? ids)
    {
        try
        {
            IEnumerable<WeekDto> weeks;

            if (ids != null && ids.Any())
            {
                var results = new List<WeekDto>();
                foreach (var id in ids)
                {
                    var week = await repository.GetByIdAsync(id);
                    if (week != null) results.Add(week);
                }

                weeks = results;
            }
            else
            {
                weeks = await repository.GetAllAsync();
            }

            return weeks.Any() ? Ok(weeks) : NotFound("No elements found.");
        }
        catch (Exception ex)
        {
            // Log error here
            return StatusCode(500, $"Error retrieving weeks: {ex.Message}");
        }
    }

    /// <summary>
    /// Bulk delete by ids
    /// </summary>
    [HttpDelete]
    public async Task<IActionResult> Delete([FromBody] List<Guid> ids)
    {
        if (ids == null || !ids.Any())
            return BadRequest("No ids provided for deletion.");

        bool anyDeleted = false;
        foreach (var id in ids)
        {
            try
            {
                var deleted = await repository.DeleteAsync(id);
                if (deleted) anyDeleted = true;
            }
            catch (Exception ex)
            {
                // Log error here
                return StatusCode(500, $"Error deleting week {id}: {ex.Message}");
            }
        }

        return anyDeleted ? NoContent() : NotFound("No elements were deleted.");
    }
}
