using Dto.Timetable;

namespace Hash;

public class Room(RoomDto dto) : Hashable, IEquatable<Room>
{
    public RoomDto Dto => dto;
    public int DtoId => dto.Id;
    public string Name => dto.Name;
    public int? Capacity => dto.Capacity;
    public string? Note => dto.Note;

    public bool Equals(Room? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return DtoId == other.DtoId && Name == other.Name && Capacity == other.Capacity && Equals(Note, other.Note);
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((Room)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(DtoId, Name, Capacity, Note);
    }
    
    internal override void WriteTo(BinaryWriter writer)
    {
        writer.Write(DtoId);
        writer.Write(Name);
        if (Capacity.HasValue) writer.Write(Capacity.Value);
        if (Note != null) writer.Write(Note);
    }
}