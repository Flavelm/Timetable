using System.Text.Json.Serialization;
using TimetableDto.Hook;

namespace TimetableDto.Timetable;

public class RoomDto : ITimetableDto
{
    [JsonPropertyName("type")] public DtoType Type => DtoType.Room;
    [JsonPropertyName("id")] public int Id { get; set; }
    [JsonPropertyName("name")] public string Name { get; set; }
    [JsonPropertyName("capacity")] public int? Capacity { get; set; }
    [JsonPropertyName("note")] public object? Note { get; set; }

    public bool Equals(RoomDto other)
    {
        return Id == other.Id 
               && Name == other.Name 
               && Capacity == other.Capacity 
               && Note is {  } note ? note.Equals(other.Note) : other.Note == null;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((RoomDto)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id, Name, Capacity, Note);
    }
}

