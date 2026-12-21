using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using System.Text.Json.Serialization;
using Dto.Timetable;
using Hash;
using TimetableTelegramBot.Services;

namespace TimetableTelegramBot.Model.Timetable;

[Table("Lessons")]
public class LessonModel : IDtoTransformable<LessonDto>, IEquatable<LessonModel>
{
    [JsonIgnore] public Guid Id { get; private set; } //NOT RANDOM!!! Depends on the values in the model!
    public int DtoId { get; private init; }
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
    public ICollection<MoodleModel>? Moodle { get; private init; }
    public int? TeacherId { get; private init; }
    public string? TeacherSurname { get; private init; }
    public string? TeacherName { get; private init; }
    public string? TeacherSecondname { get; private init; }
    public string? Note { get; private init; }
    public LessonTimeModel? Time { get; private set; }
    
    public LessonModel()
    {
    }

    public async Task UseTime(ILessonTimeService timeService)
    {
        Time = await timeService.GetTime(this);
    }

    public LessonDto ToDto()
    {
        return new LessonDto
        {
            Id = DtoId,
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
            Moodle = Moodle?.Select(m => m.ToDto()).ToArray(),
            TeacherId = TeacherId,
            TeacherSurname = TeacherSurname,
            TeacherName = TeacherName,
            TeacherSecondname = TeacherSecondname,
            Note = Note
        };
    }

    public static LessonModel From(LessonDto dto)
    {
        var model = new LessonModel
        {
            DtoId = dto.Id,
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
            Moodle = dto.Moodle is { Length: > 0 } ? dto.Moodle.Select(MoodleModel.From).ToArray() : null,
            TeacherId = dto.TeacherId,
            TeacherSurname = dto.TeacherSurname,
            TeacherName = dto.TeacherName,
            TeacherSecondname = dto.TeacherSecondname,
            Note = dto.Note,
            Time = dto.LessonTime is null ? null : new LessonTimeModel(dto.LessonTime.Start, dto.LessonTime.End)
        };

        model.Id = ComputeLessonId(dto);

        return model;
    }

    public static LessonModel From(string? dto)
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

        return From(realDto);
    }

    public bool Equals(LessonModel? other)
    {
        return other is not null
               && DtoId == other.DtoId
               && Date.Equals(other.Date)
               && GroupId == other.GroupId
               && Subgroup == other.Subgroup
               && GroupName == other.GroupName
               && GroupStudyForm == other.GroupStudyForm
               && RoomId == other.RoomId
               && RoomName == other.RoomName
               && SubjectId == other.SubjectId
               && SubjectName == other.SubjectName
               && ShortName == other.ShortName
               && Index == other.Index
               && OrdinalNumber == other.OrdinalNumber
               && Equals(Moodle, other.Moodle)
               && TeacherId == other.TeacherId
               && TeacherSurname == other.TeacherSurname
               && TeacherName == other.TeacherName
               && TeacherSecondname == other.TeacherSecondname
               && Note == other.Note;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((LessonModel)obj);
    }

    public override int GetHashCode()
    {
        var hashCode = new HashCode();
        hashCode.Add(DtoId);
        hashCode.Add(Date);
        hashCode.Add(GroupId);
        hashCode.Add(Subgroup);
        hashCode.Add(GroupName);
        hashCode.Add(GroupStudyForm);
        hashCode.Add(RoomId);
        hashCode.Add(RoomName);
        hashCode.Add(SubjectId);
        hashCode.Add(SubjectName);
        hashCode.Add(ShortName);
        hashCode.Add(Index);
        hashCode.Add(OrdinalNumber);
        hashCode.Add(Moodle);
        hashCode.Add(TeacherId);
        hashCode.Add(TeacherSurname);
        hashCode.Add(TeacherName);
        hashCode.Add(TeacherSecondname);
        hashCode.Add(Note);
        return hashCode.ToHashCode();
    }

    private static Guid ComputeLessonId(LessonDto dto)
    {
        return new Lesson(dto).ComputeKey();
    }

    // Добавьте этот защищённый конструктор копирования.
    protected LessonModel(LessonModel source)
    {
        ArgumentNullException.ThrowIfNull(source);

        Id = source.Id;
        DtoId = source.DtoId;
        Date = source.Date;
        GroupId = source.GroupId;
        Subgroup = source.Subgroup;
        GroupName = source.GroupName;
        GroupStudyForm = source.GroupStudyForm;
        RoomId = source.RoomId;
        RoomName = source.RoomName;
        SubjectId = source.SubjectId;
        SubjectName = source.SubjectName;
        ShortName = source.ShortName;
        Index = source.Index;
        OrdinalNumber = source.OrdinalNumber;
        Moodle = source.Moodle?.ToArray();
        TeacherId = source.TeacherId;
        TeacherSurname = source.TeacherSurname;
        TeacherName = source.TeacherName;
        TeacherSecondname = source.TeacherSecondname;
        Note = source.Note;
        Time = source.Time is null ? null : new LessonTimeModel(source.Time.Value);
    }
}
