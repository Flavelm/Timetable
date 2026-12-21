using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
using Dto.Timetable;

namespace Hash;

public class Lesson(LessonDto dto) : Hashable, IEquatable<Lesson>
{
    public LessonDto Dto => dto;
    public int DtoId => dto.Id;
    public DateOnly Date { get; } = DateOnly.ParseExact(dto.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture); //model.Date.ToString("O")
    public int GroupId => dto.GroupId;
    public int Subgroup => dto.Subgroup;
    public string GroupName => dto.GroupName;
    public int GroupStudyForm => dto.GroupStudyForm;
    public int? RoomId => dto.RoomId;
    public string? RoomName => dto.RoomName;
    public int SubjectId => dto.SubjectId;
    public string SubjectName => dto.SubjectName;
    public string ShortName => dto.ShortName;
    public string Index => dto.Index;
    public int OrdinalNumber => dto.OrdinalNumber;
    public ICollection<Moodle>? Moodle { get; } =
        dto.Moodle?.Select(Hash.Moodle.From).ToList();
    public int? TeacherId => dto.TeacherId;
    public string? TeacherSurname => dto.TeacherSurname;
    public string? TeacherName => dto.TeacherName;
    public string? TeacherSecondname => dto.TeacherSecondname;
    public string? Note => dto.Note;
    
    public bool Equals(Lesson? other)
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
               && (Equals(Moodle, other.Moodle) || (Moodle != null && other.Moodle != null && Moodle.SequenceEqual(other.Moodle)))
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
        return Equals((Lesson)obj);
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
        if (Moodle != null)
        {
            foreach (var m in Moodle)
            {
                hashCode.Add(m);
            }
        }
        hashCode.Add(TeacherId);
        hashCode.Add(TeacherSurname);
        hashCode.Add(TeacherName);
        hashCode.Add(TeacherSecondname);
        hashCode.Add(Note);
        return hashCode.ToHashCode();
    }

    internal override void WriteTo(BinaryWriter writer)
    {
        writer.Write(DtoId);
        if (Date != default) writer.Write(Date.ToString("O", CultureInfo.InvariantCulture));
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