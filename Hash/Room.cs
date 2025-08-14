using Dto.Timetable;

namespace Hash.Timetable;

public class Room(RoomDto dto) : Hashable
{
    public RoomDto Dto => dto;
    public int DtoId => dto.Id;
    public string Name => dto.Name;
    public int? Capacity => dto.Capacity;
    public string? Note => dto.Note;
    
    public void WriteTo(BinaryWriter writer)
    {
        writer.Write(DtoId);
        writer.Write(Name);
        if (Capacity.HasValue) writer.Write(Capacity.Value);
        if (Note != null) writer.Write(Note);
    }
}