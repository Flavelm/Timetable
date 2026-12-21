using Time.Client;
using Time.Model.Lesson;

namespace Time.Service;

public class StartupTimeCache(
    LessonClient client,
    [FromKeyedServices("Cache")] ILessonTimeService lessonTimeService,
    ILogger<StartupTimeCache> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using (logger.BeginScope($"Caching actual time for lessons {nameof(StartupTimeCache)}"))
        {
            List<Task> tasks = new List<Task>();
            try
            {
                IAsyncEnumerable<LessonModel?> lessonsStream = client.GetLessonsAsync(stoppingToken);
                await foreach (var lesson in lessonsStream)
                {
                    if (lesson != null)
                    {
                        logger.LogTrace("Sending request for lesson {lesson.Id}", lesson.Id);
                        tasks.Add(lessonTimeService.GetTimeAsync(lesson));
                    }
                    else
                    {
                        logger.LogError("Null in lessons sequence!");
                    }
                }

                logger.LogInformation("Waiting for complete {lessons} caching tasks", tasks.Count);
                Task.WaitAll(tasks.ToArray(), stoppingToken);
                logger.LogInformation("Completed {lessons} caching tasks", tasks.Count);
            }
            catch (Exception e)
            {
                logger.LogError(e, "Cache update skipped");
            }
        }
    }
}