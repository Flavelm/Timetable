using System.Text.Json.Serialization;
using TimetableDto.Timetable;
using TimetableHookApi.DtoMapping;
using TimetableHookApi.Models.Abstracts;

namespace TimetableHookApi.Models.Timetable;

public class TeacherModel : ITimetableModel, IDtoTransformable, IEquatable<TeacherModel>
{
    private bool _constructed;
    
    [JsonIgnore] public bool IsDirectDto => true;
    [JsonIgnore] public ModelMap? ReflectionMap => null;
    
    public int DtoId { get; init; }
    public string Name { get; init; }
    public int GetId { get; init; }
    public bool IsTeacher { get; init; }
    
    private void ThrowIf(bool constructed)
    {
        if (_constructed == constructed)
            throw new InvalidOperationException("Object already constructed");
    }

    public object ToDirectDto()
    {
        ThrowIf(false);
        return new TeacherDto
        {
            Id = DtoId,
            Name = Name,
            GetId = GetId,
            IsTeacher = IsTeacher
        };
    }
    
    public static TeacherModel FromDto(TeacherDto dto)
    {
        return new TeacherModel
        {
            DtoId = dto.Id,
            Name = dto.Name,
            GetId = dto.GetId,
            IsTeacher = dto.IsTeacher,
            _constructed = true
        };
    }

    public bool Equals(TeacherModel? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return DtoId == other.DtoId && Name == other.Name && GetId == other.GetId && IsTeacher == other.IsTeacher;
    }

    public bool Equals(ITimetableModel? o) => Equals(o as TeacherModel);

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((TeacherModel)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(_constructed, DtoId, Name, GetId, IsTeacher);
    }
}