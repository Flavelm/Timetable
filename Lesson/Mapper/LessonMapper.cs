using System.Globalization;
using System.Linq;
using System.Text.Json;
using Dto.Converters;
using Dto.Timetable;
using Lesson.Model.Lesson;

namespace Lesson.Mapper;

public class LessonMapper
    : DtoMapper<LessonDto, LessonModel>, IMapper<LessonDto, LessonModel>, IMapper<LessonModel, LessonDto>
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
    
    public override LessonModel Convert(LessonDto dto) {
        var model = new LessonModel
        {
            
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
            Moodle = dto.Moodle is { Length: > 0 }
                ? dto.Moodle.Select(Model.Lesson.Moodle.From).ToArray()
                : null,
            TeacherId = dto.TeacherId,
            TeacherSurname = dto.TeacherSurname,
            TeacherName = dto.TeacherName,
            TeacherSecondname = dto.TeacherSecondname,
            Note = dto.Note,
            Time = dto.LessonTime != null ? LessonTime.From(dto.LessonTime) : null
        };
        
        model.ComputeId();

        return model;
    }

    public override LessonDto Convert(LessonModel model) => new()
    {
        InternalId = model.Id.ToString(),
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
        Moodle = model.Moodle?.Select(m => m.ToDto()).ToArray(),
        TeacherId = model.TeacherId,
        TeacherSurname = model.TeacherSurname,
        TeacherName = model.TeacherName,
        TeacherSecondname = model.TeacherSecondname,
        Note = model.Note,
        LessonTime = model.Time.HasValue ? new LessonTimeMapper().Convert(model.Time.Value) : null
    };
}
