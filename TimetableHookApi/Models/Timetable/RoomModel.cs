using System.Text.Json.Serialization;
using TimetableDto.Timetable;
using TimetableHookApi.DtoMapping;
using TimetableHookApi.Models.Abstracts;

namespace TimetableHookApi.Models.Timetable;

public class RoomModel : ITimetableModel, IDtoTransformable, IEquatable<RoomModel>
{
    private bool _constructed;
    
    [JsonIgnore] public bool IsDirectDto => true;
    [JsonIgnore] public ModelMap? ReflectionMap => null;
    
    public int DtoId { get; init; }
    public string Name { get; init; }
    public int? Capacity { get; init; }
    public object? Note { get; init; }
    
    private void ThrowIf(bool constructed)
    {
        if (_constructed == constructed)
            throw new InvalidOperationException("Object already constructed");
    }
    
    public object ToDirectDto()
    {
        ThrowIf(false);
        return new RoomDto()
        {
            Id = DtoId,
            Name = Name,
            Capacity = Capacity,
            Note = Note
        };
    }
    
    public static RoomModel FromDto(RoomDto dto)
    {
        return new()
        {
            DtoId = dto.Id,
            Name = dto.Name,
            Capacity = dto.Capacity,
            Note = dto.Note,
            _constructed = true
        };
    }


    public bool Equals(RoomModel? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return DtoId == other.DtoId && Name == other.Name && Capacity == other.Capacity && Equals(Note, other.Note);
    }

    public bool Equals(ITimetableModel? o)
    {
        return Equals(o as RoomModel);
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((RoomModel)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(_constructed, DtoId, Name, Capacity, Note);
    }
}