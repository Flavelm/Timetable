using Time.Model;
using Time.Model.Lesson;

namespace Time.Service.LessonTimeService;

public class PriorityLessonTimeService(
    [FromKeyedServices("Local")] ILessonTimeService local,
    [FromKeyedServices("Script")] ILessonTimeService script,
    ILogger<PriorityLessonTimeService> logger) : ILessonTimeService
{
    public async Task<LessonTime?> GetTimeAsync(LessonModel model)
    {
        try
        {
            var scriptTime = await script.GetTimeAsync(model);
            if (scriptTime != null)
                return scriptTime;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Cant get script time");
        }

        try
        {
            return await local.GetTimeAsync(model);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Cant get local time");
        }

        return null;
    }
}