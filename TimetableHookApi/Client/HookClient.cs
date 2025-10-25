using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Dto.Timetable;
using Hash;
using TimetableDto.Timetable;
using TimetableDto.Types;
using TimetableHookApi.Contexts;
using TimetableHookApi.DtoMapping;
using TimetableHookApi.Models.ChangeTracker;
using TimetableHookApi.Models.Timetable;
using TimetableHookApi.Services;
using MoodleDto = Dto.Timetable.MoodleDto;

namespace TimetableHookApi.Client;

public class HookClient(
    ILogger<HookClient> logger, 
    HttpClient client, 
    IServiceProvider sp) 
    : BaseClient(client, sp.GetRequiredService<IJsonSerializerOptions>()), IHookClient
{
    public Task SendChanges(IDifferenceList[] differences, CancellationToken cancellationToken)
    {
        using IServiceScope scope = sp.CreateScope();
        
        HookContext context = scope.ServiceProvider.GetRequiredService<HookContext>();
            
        var start = DateTime.Now;
        List<Task> sendTasks = new();

        int hooksCount = 0;
        
        foreach (var hook in context.Hook)
        {
            foreach (var difference in differences)
            {
                if (cancellationToken.IsCancellationRequested)
                    throw new TaskCanceledException();
                try
                {
                    logger.LogInformation("Sending changes to {}", hook.Url);

                    CancellationTokenSource tokenSource0 = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                    
                    sendTasks.Add(Task.Run(async () =>
                    {
                        try
                        {
                            var obj = difference.ToDto();
                            string serialized = JsonSerializer.Serialize(obj);
                            await SendChanges(hook.AsHttpRequest, serialized, tokenSource0.Token);
                        }
                        catch (Exception e)
                        {
                            logger.LogWarning(e, "Failed send changes to {}", hook.Url);
                        }
                    }, tokenSource0.Token));
                }
                catch (Exception e)
                {
                    logger.LogError("Error while sending task: {}", e);
                }
            }

            hooksCount++;
        }
        
        sendTasks.Add(Task.Run(async () =>
        {
            List<DifferenceList<LessonModel>> lessonDiff = differences
                    .Where(e => e is DifferenceList<LessonModel> && e.HasDifference)
                    .Select(e => ((DifferenceList<LessonModel>)e))
                    .ToList();
            foreach (var differenceList in lessonDiff)
            {
                foreach (var lessonModel in differenceList.Added)
                {
                    TimetableLessonDto dto = (TimetableLessonDto)lessonModel.ToDto()!;
                    LessonDto dto0 = new LessonDto
                    {
                        Id = dto.Id,
                        Date = dto.Date,
                        GroupId = dto.GroupId,
                        GroupName = dto.GroupName,
                        GroupStudyForm = dto.GroupStudyForm,
                        RoomId = dto.RoomId,
                        RoomName = dto.RoomName,
                        SubjectId = dto.SubjectId,
                        SubjectName = dto.SubjectName,
                        ShortName = dto.ShortName,
                        Index = dto.Index,
                        OrdinalNumber = dto.OrdinalNumber,
                        Moodle = dto.Moodle != null ? JsonSerializer.Deserialize<List<Dto.Source.MoodleDto>>(dto.Moodle).Select(e => new Dto.Timetable.MoodleDto()
                            {
                                MoodleType = e.MoodleType,
                                Url = e.Url,
                                Date = e.Date,
                                Time = e.Time
                            }).ToArray() : null,
                        TeacherId = dto.TeacherId,
                        TeacherSurname = dto.TeacherSurname,
                        TeacherName = dto.TeacherName,
                        TeacherSecondname = dto.TeacherSecondname,
                        Note = dto.Note
                    };
                    
                    var response = await client.SendAsync(new HttpRequestMessage()
                    {
                        Method = HttpMethod.Post,
                        RequestUri = new Uri("http://time-api.local:5002/Time/"),
                        Content = new StringContent(JsonSerializer.Serialize(dto0), Encoding.UTF8, "application/json")
                    }, cancellationToken);

                    try
                    {
                        response.EnsureSuccessStatusCode();
                    }
                    catch (Exception e)
                    {
                        logger.LogError(e, "Time POST response ({0}): body: {1} payload: {2}", response.StatusCode, await response.Content.ReadAsStringAsync(cancellationToken), await response.RequestMessage.Content.ReadAsStringAsync(cancellationToken));
                    }
                }

                var delResponse = await client.SendAsync(new HttpRequestMessage()
                {
                    Method = HttpMethod.Delete,
                    RequestUri = new Uri("http://time-api.local:5002/Time/"),
                    Content = JsonContent.Create(differenceList.Removed.Select(e =>
                    {
                        TimetableLessonDto dto = (TimetableLessonDto)e.ToDto()!;
                        LessonDto dto0 = new LessonDto
                        {
                            Id = dto.Id,
                            Date = dto.Date,
                            GroupId = dto.GroupId,
                            GroupName = dto.GroupName,
                            GroupStudyForm = dto.GroupStudyForm,
                            RoomId = dto.RoomId,
                            RoomName = dto.RoomName,
                            SubjectId = dto.SubjectId,
                            SubjectName = dto.SubjectName,
                            ShortName = dto.ShortName,
                            Index = dto.Index,
                            OrdinalNumber = dto.OrdinalNumber,
                            Moodle = dto.Moodle != null ? JsonSerializer.Deserialize<List<Dto.Source.MoodleDto>>(dto.Moodle).Select(e => new Dto.Timetable.MoodleDto()
                            {
                                MoodleType = e.MoodleType,
                                Url = e.Url,
                                Date = e.Date,
                                Time = e.Time
                            }).ToArray() : null,
                            TeacherId = dto.TeacherId,
                            TeacherSurname = dto.TeacherSurname,
                            TeacherName = dto.TeacherName,
                            TeacherSecondname = dto.TeacherSecondname,
                            Note = dto.Note
                        };

                        Hash.Lesson lesson = new Lesson(dto0);
                        Guid id = lesson.ComputeKey();
                        return id;
                    }))
                }, cancellationToken);
                
                try
                {
                    delResponse.EnsureSuccessStatusCode();
                }
                catch (Exception e)
                {
                    logger.LogError(e, "Time DELETE response ({0}): body: {1} payload: {2}", delResponse.StatusCode, await delResponse.Content.ReadAsStringAsync(cancellationToken), await delResponse.RequestMessage.Content.ReadAsStringAsync(cancellationToken));
                    throw;
                }
            }
        }, cancellationToken));

        CancellationTokenSource tokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        
        Task.WaitAll(sendTasks.ToArray(), tokenSource.Token);
        
        logger.LogInformation("Milliseconds spent on sending {} to {} hooks", (DateTime.Now - start).TotalMilliseconds, hooksCount);
        return Task.CompletedTask;
    }
}