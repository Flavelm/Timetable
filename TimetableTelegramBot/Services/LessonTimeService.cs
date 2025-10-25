using System.Collections.Immutable;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Dto.Timetable;
using Microsoft.Extensions.Options;
using TimetableDto.Timetable;
using TimetableTelegramBot.Model.Timetable;
using TimetableTelegramBot.Options;
using MoodleDto = Dto.Timetable.MoodleDto;

namespace TimetableTelegramBot.Services;

public class LessonTimeService : ILessonTimeService, IDisposable
{
    private readonly IDisposable? _subscribeDisposable;
    private readonly HttpClient _client;
    private readonly IExceptionReport _report;

    public IDictionary<DayOfWeek, string> DayOfWeekName { get; private set; }
    public string TimeUrl { get; private set; }
    public LessonDayModel Default => throw new NotImplementedException();
    public IDictionary<DayOfWeek, LessonDayModel> Days => throw new NotImplementedException();

    public LessonTimeService(IOptionsMonitor<TimeModelOptions> options, IExceptionReport report, HttpClient client)
    {
        _report = report;
        _client = client;
        _subscribeDisposable = options.OnChange(OptionsOnChange);
        TimeModelOptions opt = options.CurrentValue;

        SetFrom(opt);
    }

    private void SetFrom(TimeModelOptions opt)
    {
       DayOfWeekName = opt.DayOfWeekName
            .ToImmutableDictionary(
                e => Enum.Parse<DayOfWeek>(e.Key),
                e => e.Value
            );
       TimeUrl = opt.TimeUrl;
    }

    public LessonTimeModel? GetTime(LessonModel model)
    {
        try
        {
            TimetableLessonDto dto = model.ToDto();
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
                Moodle = dto.Moodle != null ? JsonSerializer.Deserialize<List<Dto.Source.MoodleDto>>(dto.Moodle).Select(e => new MoodleDto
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
                    
            var response = _client.Send(new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri(TimeUrl),
                Content = new StringContent(JsonSerializer.Serialize(dto0), Encoding.UTF8, "application/json")
            });

            if (!response.IsSuccessStatusCode)
                return null;
                
            var timeDto = response.Content.ReadFromJsonAsync<LessonTimeDto>().GetAwaiter().GetResult();
            
            return new LessonTimeModel(timeDto.Start, timeDto.End);
        }
        catch (Exception e)
        {
            _report.Report(e).GetAwaiter().GetResult();
            throw;
        }
    }

    private void OptionsOnChange(TimeModelOptions opt, string? name)
    {
        SetFrom(opt);
    }

    public void Dispose()
    {
        _subscribeDisposable?.Dispose();
    }
}