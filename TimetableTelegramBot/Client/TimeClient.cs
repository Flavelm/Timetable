using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Dto.Timetable;
using Hash;
using Microsoft.Extensions.Logging;
using TimetableDto.Timetable;
using TimetableTelegramBot.Model.Timetable;
using TimetableTelegramBot.Services;
using MoodleDto = Dto.Timetable.MoodleDto;

namespace TimetableTelegramBot.Client;

public class TimeClient(
    ILogger<TimeClient> logger,
    HttpClient client,
    IExceptionReport report)
{
    public async Task<LessonTimeModel?> PostTimeAsync(TimetableLessonDto dto)
    {
        try
        {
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
                Moodle = dto.Moodle != null ? JsonSerializer.Deserialize<List<Dto.Source.MoodleDto>>(dto.Moodle)!.Select(e => new MoodleDto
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

            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                Content = new StringContent(JsonSerializer.Serialize(dto0), Encoding.UTF8, "application/json")
            };
            
            var response = await client.SendAsync(request);
            
            logger.LogTrace("Lessons sent to the time service: code {0}, payload: {1}, response body: {2}",
                response.StatusCode,
                await request.Content.ReadAsStringAsync(),
                await response.Content.ReadAsStringAsync()
                );

            if (!response.IsSuccessStatusCode)
            {
                logger.LogInformation(
                        "Unsuccessful response code from the time service. Response code: {0}, Payload: {1}, Response: {2}",
                        response.StatusCode,
                        await request.Content.ReadAsStringAsync(),
                        await response.Content.ReadAsStringAsync()
                    );
                return null;
            }
                
            var timeDto = await response.Content.ReadFromJsonAsync<LessonTimeDto>();

            if (timeDto == null)
                throw new Exception("The time service returned an error.");
            
            logger.LogTrace("Received time dto with time from {Start} to {End}", timeDto.Start, timeDto.End);
            
            return new LessonTimeModel(timeDto.Start, timeDto.End);
        }
        catch (Exception e)
        {
            report.Report(e).GetAwaiter().GetResult();
            throw;
        }
    }
    
    public Task<LessonTimeModel?> GetTimeAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task DeleteTime(List<Guid> ids)
    {
        logger.LogTrace("Sending lessons for deletion {}", string.Join(',', ids));
        var response = await client.SendAsync(new HttpRequestMessage
        {
            Method = HttpMethod.Delete,
            Content = new StringContent(JsonSerializer.Serialize(new { ids }), Encoding.UTF8, "application/json")
        });
        logger.LogTrace("Lessons delete request code {}", response);
    }
    
    public async Task DeleteTime(List<TimetableLessonDto> dtos)
    {
        List<Guid> ids = dtos.Select(dto =>
        {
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
                Moodle = dto.Moodle != null
                    ? JsonSerializer.Deserialize<List<Dto.Source.MoodleDto>>(dto.Moodle)!.Select(moodleDto =>
                        new MoodleDto
                        {
                            MoodleType = moodleDto.MoodleType,
                            Url = moodleDto.Url,
                            Date = moodleDto.Date,
                            Time = moodleDto.Time
                        }).ToArray()
                    : null,
                TeacherId = dto.TeacherId,
                TeacherSurname = dto.TeacherSurname,
                TeacherName = dto.TeacherName,
                TeacherSecondname = dto.TeacherSecondname,
                Note = dto.Note
            };
            Hash.Lesson lesson = new Lesson(dto0);
            Guid id = lesson.ComputeKey();
            return id;
        }).ToList();
        await DeleteTime(ids);
    }
}