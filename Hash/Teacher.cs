using Dto.Timetable;

namespace Hash.Timetable;

public class Teacher(TeacherDto dto) : Hashable
{
    public TeacherDto Dto => dto;
    public int DtoId => dto.Id;
    public string Name => dto.Name;
    public bool IsTeacher => dto.IsTeacher;
    
    public void WriteTo(BinaryWriter writer)
    {
        writer.Write(DtoId);
        writer.Write(Name);
        writer.Write(IsTeacher);
    }
}