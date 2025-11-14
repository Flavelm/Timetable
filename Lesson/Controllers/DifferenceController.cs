using Dto.Converters;
using Dto.Hook;
using Dto.Timetable;
using Lesson.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lesson.Controllers;

[ApiController]
[Route("[controller]")]
[Produces("application/json")]
public class DifferenceController(
    ILogger<DifferenceController> logger,
    ILessonService lessonService,
    IGroupService groupService,
    ITeacherService teacherService,
    IRoomService roomService,
    IWeekService weekService) 
    : ControllerBase
{
    [HttpPost("Lessons")]
    public async Task<IActionResult> UpdateLessonsAsync([FromBody] DifferenceList<LessonDto> difference)
    {
        return await UpdateAsync(lessonService, difference);
    }

    [HttpPost("Groups")]
    public async Task<IActionResult> UpdateGroupsAsync([FromBody] DifferenceList<GroupDto> difference)
    {
        return await UpdateAsync(groupService, difference);
    }

    [HttpPost("Teachers")]
    public async Task<IActionResult> UpdateTeachersAsync([FromBody] DifferenceList<TeacherDto> difference)
    {
        return await UpdateAsync(teacherService, difference);
    }

    [HttpPost("Rooms")]
    public async Task<IActionResult> UpdateRoomsAsync([FromBody] DifferenceList<RoomDto> difference)
    {
        return await UpdateAsync(roomService, difference);
    }

    [HttpPost("Weeks")]
    public async Task<IActionResult> UpdateWeeksAsync([FromBody] DifferenceList<WeekDto> difference)
    {
        return await UpdateAsync(weekService, difference);
    }

    private async Task<IActionResult> UpdateAsync<T>(IRepositoryService<T> service, DifferenceList<T>? difference) 
        where T : IDto
    {
        if (difference == null)
        {
            return BadRequest();
        }
        
        if (difference.Removed.Count == 0 && difference.Added.Count == 0)
        {
            logger.LogInformation("Empty changes list received");
            return Ok();
        }

        try
        {
            await service.UpdateAsync(difference);
            return Ok();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Exception while updating by diff list");
            return StatusCode(500, new { message = "Internal server error" });
        }
    }
}