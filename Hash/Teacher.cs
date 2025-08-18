using Dto.Timetable;

namespace Hash;

public class Teacher(TeacherDto dto) : Hashable, IEquatable<Teacher>
{
    public TeacherDto Dto => dto;
    public int DtoId => dto.Id;
    public string Name => dto.Name;
    public bool IsTeacher => dto.IsTeacher;
    
    public bool Equals(Teacher? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return DtoId == other.DtoId && Name == other.Name && IsTeacher == other.IsTeacher;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((Teacher)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(DtoId, Name, IsTeacher);
    }
    
    internal override void WriteTo(BinaryWriter writer)
    {
        writer.Write(DtoId);
        writer.Write(Name);
        writer.Write(IsTeacher);
    }
}