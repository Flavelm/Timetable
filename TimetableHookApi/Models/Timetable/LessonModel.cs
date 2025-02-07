using System.Text.Json.Serialization;
using TimetableDto.Timetable;
using TimetableHookApi.DtoMapping;
using TimetableHookApi.Models.Abstracts;

namespace TimetableHookApi.Models.Timetable;

public class LessonModel : ITimetableModel, IDtoTransformable, IEquatable<LessonModel>
{
    private bool _constructed;
    
    [JsonIgnore] public bool IsDirectDto => true;
    [JsonIgnore] public ModelMap? ReflectionMap => null;
    
    public int DtoId { get; init; }
    public DateOnly Date { get; init; }
    public int GroupId { get; init; }
    public int Subgroup { get; init; }
    public string GroupName { get; init; }
    public int GroupStudyForm { get; init; }
    public int? RoomId { get; init; } //Nullable (ex Производственная практика)
    public string? RoomName { get; init; }
    public int SubjectId { get; init; }
    public string SubjectName { get; init; }
    public string ShortName { get; init; }
    public string Index { get; init; }
    public int OrdinalNumber { get; init; }
    public string? Moodle { get; init; }
    public int? TeacherId { get; init; } //Nullable (ex Производственная практика)
    public string? TeacherSurname { get; init; }
    public string? TeacherName { get; init; }
    public string? TeacherSecondname { get; init; }
    public string? Note { get; init; }

    private void ThrowIf(bool constructed)
    {
        if (_constructed == constructed)
            throw new InvalidOperationException("Object already constructed");
    }

    public object ToDirectDto()
    {
        ThrowIf(false);
        return new TimetableLessonDto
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
            Moodle = Moodle,
            TeacherId = TeacherId,
            TeacherSurname = TeacherSurname,
            TeacherName = TeacherName,
            TeacherSecondname = TeacherSecondname,
            Note = Note
        };
    }

    public static LessonModel FromDto(TimetableLessonDto dto)
    {
        return new LessonModel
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
            Moodle = dto.Moodle,
            TeacherId = dto.TeacherId,
            TeacherSurname = dto.TeacherSurname,
            TeacherName = dto.TeacherName,
            TeacherSecondname = dto.TeacherSecondname,
            Note = dto.Note,
            _constructed = true
        };
    }

    public bool Equals(LessonModel? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return DtoId == other.DtoId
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
               && Moodle == other.Moodle
               && TeacherId == other.TeacherId 
               && TeacherSurname == other.TeacherSurname
               && TeacherName == other.TeacherName 
               && TeacherSecondname == other.TeacherSecondname
               && Note == other.Note;
    }
    
    public bool Equals(ITimetableModel? o)
    {
        if (o is null) return false;
        if (ReferenceEquals(this, o)) return true;
        return Equals(o as LessonModel);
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
}