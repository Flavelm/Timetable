using System.Globalization;
using System.Text.Json;
using Dto.Converters;
using Dto.Timetable;
using Time.Model.Lesson;

namespace Time.Model.Mapper;

public class LessonModelDtoMapper : DtoMapper<LessonDto, LessonModel>, IMapper<LessonDto, LessonModel>
{
    public LessonModel Convert(string? dto)
    {
        if (dto == null)
            throw new ArgumentException("Not valid lesson dto", nameof(dto));
        LessonDto? realDto;
        try
        {
            realDto = JsonSerializer.Deserialize<LessonDto>(dto);
        }
        catch (JsonException exception)
        {
            throw new AggregateException(new FormatException($"Invalid lesson format: {dto}"), exception);
        }
        if (realDto == null)
            throw new ArgumentException("Not valid lesson dto", nameof(dto));
        return Convert(realDto);
    }

    public override LessonModel Convert(LessonDto dto) => new()
    {
        Id = dto.InternalId != null ? Guid.Parse(dto.InternalId) : Guid.Empty,
        DtoId = dto.Id,
        Date = DateOnly.ParseExact(dto.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture),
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
        Moodle = dto.Moodle?.Select(MoodleModel.From).ToArray(),
        TeacherId = dto.TeacherId,
        TeacherSurname = dto.TeacherSurname,
        TeacherName = dto.TeacherName,
        TeacherSecondname = dto.TeacherSecondname,
        Note = dto.Note
    };
    
    public override LessonDto Convert(LessonModel model) => new()
    {
        InternalId = model.Id != Guid.Empty ? model.Id.ToString() : null,
        Id = model.DtoId,
        Date = model.Date.ToString("O"),
        GroupId = model.GroupId,
        Subgroup = model.Subgroup,
        GroupName = model.GroupName,
        GroupStudyForm = model.GroupStudyForm,
        RoomId = model.RoomId,
        RoomName = model.RoomName,
        SubjectId = model.SubjectId,
        SubjectName = model.SubjectName,
        ShortName = model.ShortName,
        Index = model.Index,
        OrdinalNumber = model.OrdinalNumber,
        Moodle = model.Moodle?.Select(e => e.ToDto()).ToArray(),
        TeacherId = model.TeacherId,
        TeacherSurname = model.TeacherSurname,
        TeacherName = model.TeacherName,
        TeacherSecondname = model.TeacherSecondname,
        Note = model.Note
    };
}