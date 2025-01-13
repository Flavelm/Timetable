using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using TimetableDto.Timetable;
using TimetableTelegramBot.Services;

namespace TimetableTelegramBot.Model.Timetable;

public class LessonModel : IDtoTransformable<TimetableLessonDto>, IEquatable<LessonModel>, IBinaryTransformable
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
    
    public void UseTime(ILessonTimeService timeService)
    {
        Time = timeService.GetTime(OrdinalNumber, Date, GroupStudyForm);
    }

    public TimetableLessonDto ToDto()
    {
        var dto = new TimetableLessonDto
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
            Moodle = MoodleModel.ToString(Moodle),
            TeacherId = TeacherId,
            TeacherSurname = TeacherSurname,
            TeacherName = TeacherName,
            TeacherSecondname = TeacherSecondname,
            Note = Note
        };
        
        return dto;
    }

    public static LessonModel From(TimetableLessonDto dto)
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
            Moodle = !string.IsNullOrWhiteSpace(dto.Moodle) ? MoodleModel.FromArray(dto.Moodle) : null,
            TeacherId = dto.TeacherId,
            TeacherSurname = dto.TeacherSurname,
            TeacherName = dto.TeacherName,
            TeacherSecondname = dto.TeacherSecondname,
            Note = dto.Note
        };

        using var md5 = MD5.Create();
        MemoryStream stream = new MemoryStream();
        BinaryWriter writer = new BinaryWriter(stream, Encoding.UTF8);
        model.WriteTo(writer);

        byte[] hash = md5.ComputeHash(stream.GetBuffer());
        model.Id = new Guid(hash);

        return model;
    }
    
    public static LessonModel From(string? dto)
    {
        if (dto == null)
            throw new ArgumentException("Not valid lesson dto", nameof(dto));
        TimetableLessonDto? realDto;
        try
        {
            realDto = JsonSerializer.Deserialize<TimetableLessonDto>(dto);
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

    public void WriteTo(BinaryWriter writer)
    {
        writer.Write(DtoId);
        if (RoomId != null) writer.Write(Date.ToString("d", CultureInfo.InvariantCulture));
        writer.Write(GroupId);
        writer.Write(Subgroup);
        writer.Write(GroupName);
        writer.Write(GroupStudyForm);
        if (RoomId != null) writer.Write(RoomId.Value);
        if (RoomName != null) writer.Write(RoomName);
        writer.Write(SubjectId);
        writer.Write(SubjectName);
        writer.Write(ShortName);
        writer.Write(Index);
        writer.Write(OrdinalNumber);
        if (Moodle != null) Moodle.ToList().ForEach(e => e.WriteTo(writer));
        if (TeacherId != null) writer.Write(TeacherId.Value);
        if (TeacherSurname != null) writer.Write(TeacherSurname);
        if (TeacherName != null) writer.Write(TeacherName);
        if (TeacherSecondname != null) writer.Write(TeacherSecondname);
        if (Note != null) writer.Write(Note);
    }
}