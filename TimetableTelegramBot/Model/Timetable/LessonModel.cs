using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using TimetableDto.Timetable;
using TimetableTelegramBot.Services;

namespace TimetableTelegramBot.Model.Timetable;

public class LessonModel : ITimetableModel<TimetableLessonDto>
{
    public int Id { get; private init; } 
    public DateOnly Date { get; private init; }
    public int GroupId { get; private init; }
    public int Subgroup { get; private init; }
    public string GroupName { get; private init; }
    public int GroupStudyForm { get; private init; }
    public int? RoomId { get; private init; }
    public string? RoomName { get; private init; }
    public int SubjectId { get; private init; }
    public string SubjectName { get; private init; }
    public string ShortName { get; private init; }
    public string Index { get; private init; }
    public int OrdinalNumber { get; private init; }
    public MoodleModel[]? Moodle { get; private init; }
    public int? TeacherId { get; private init; }
    public string? TeacherSurname { get; private init; }
    public string? TeacherName { get; private init; } 
    public string? TeacherSecondname { get; private init; }
    public string? Note { get; private init; }
    public LessonTimeModel? Time { get; private set; }

    public void UseTime(ILessonTimeService timeService)
    {
        Time = timeService.GetTime(Date.DayOfWeek, OrdinalNumber);
    }

    public TimetableLessonDto ToDto()
    {
        return new TimetableLessonDto
        {
            Id = Id,
            Date = Date.ToString("yyyy-MM-dd"),
            GroupId = GroupId,
            Subgroup = Subgroup,
            GroupName = GroupName,
            GroupStudyForm = GroupStudyForm,
            RoomId = RoomId,
            RoomName = RoomName,
            SubjectId = SubjectId,
            SubjectName = SubjectName,
            ShortName = ShortName,
            Index = Index,
            OrdinalNumber = OrdinalNumber,
            Moodle = Moodle is {  } ? JsonSerializer.Serialize(Moodle.Select(e => e.ToDto()), new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
                Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower) }
            }) : null,
            TeacherId = TeacherId,
            TeacherSurname = TeacherSurname,
            TeacherName = TeacherName,
            TeacherSecondname = TeacherSecondname,
            Note = Note
        };
    }
    
    public static LessonModel From(TimetableLessonDto dto)
    {
        return new LessonModel
        {
            Id = dto.Id,
            Date = DateOnly.Parse(dto.Date),
            GroupId = dto.GroupId,
            Subgroup = dto.Subgroup,
            GroupName = dto.GroupName,
            GroupStudyForm = dto.GroupStudyForm,
            RoomId = dto.RoomId,
            RoomName = dto.RoomName,
            SubjectId = dto.SubjectId,
            SubjectName = dto.SubjectName,
            ShortName = dto.ShortName,
            Index = dto.Index,
            OrdinalNumber = dto.OrdinalNumber,
            Moodle = !string.IsNullOrWhiteSpace(dto.Moodle) ? MoodleModel.FromArray(dto.Moodle) : null,
            TeacherId = dto.TeacherId,
            TeacherSurname = dto.TeacherSurname,
            TeacherName = dto.TeacherName,
            TeacherSecondname = dto.TeacherSecondname,
            Note = dto.Note
        };
    }
    
    public static LessonModel From(string? dto)
    {
        if (dto == null)
            throw new ArgumentException("Not valid lesson dto", nameof(dto));
        TimetableLessonDto? realDto = JsonSerializer.Deserialize<TimetableLessonDto>(dto);
        if (realDto == null)
            throw new ArgumentException("Not valid lesson dto", nameof(dto));
        return From(realDto);
    }
}