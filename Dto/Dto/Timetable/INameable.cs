namespace Dto.Timetable;

public interface INameable : ITimetableDto
{ 
    public int Id { get; }
    public string Name { get; }
}