using System.Text.Json.Serialization;
using TimetableDto.Timetable;
using TimetableHookApi.DtoMapping;
using TimetableHookApi.Models.Abstracts;

namespace TimetableHookApi.Models.Timetable;

public class GroupModel : ITimetableModel, IDtoTransformable,  IEquatable<GroupModel>
{
    private bool _constructed;

    [JsonIgnore] public bool IsDirectDto => true;
    [JsonIgnore] public ModelMap? ReflectionMap => null;
    
    public int DtoId { get; init; }
    public string Name { get; init; }
    public int? CuratorId { get; init; }
    public string? CuratorName { get; init; }
    public DateOnly StartDate { get; init; }
    public DateOnly EndDate { get; init; }
    public int StudyForm { get; init; }
    public int Course { get; init; }
    public GroupModel[] Child { get; init; }
    
    private void ThrowIf(bool constructed)
    {
        if (_constructed == constructed)
            throw new InvalidOperationException("Object already constructed");
    }

    public object ToDirectDto()
    {
        ThrowIf(false);
        return new GroupDto
        {
            Id = DtoId,
            Name = Name,
            CuratorId = CuratorId,
            CuratorName = CuratorName,
            StartDate = StartDate.ToString("yyyy-MM-dd"),
            EndDate = EndDate.ToString("yyyy-MM-dd"),
            StudyForm = StudyForm,
            Course = Course
        };
    }
    
    public static GroupModel FromDto(GroupDto dto)
    {
        return new GroupModel
        {
            DtoId = dto.Id,
            Name = dto.Name,
            CuratorId = dto.CuratorId,
            CuratorName = dto.CuratorName,
            StartDate = DateOnly.Parse(dto.StartDate),
            EndDate = DateOnly.Parse(dto.EndDate),
            StudyForm = dto.StudyForm,
            Course = dto.Course,
            Child = dto.Child.Select(FromDto).ToArray(),
            _constructed = true
        };
    }

    public bool Equals(GroupModel? o)
    {
        return o is {  } other 
            && DtoId == other.DtoId
            && Name == other.Name 
            && CuratorId == other.CuratorId
            && CuratorName == other.CuratorName 
            && StartDate == other.StartDate
            && EndDate == other.EndDate
            && StudyForm == other.StudyForm 
            && Course == other.Course 
            && Child.Equals(other.Child);
    }

    public bool Equals(ITimetableModel? o)
    {
        if (o is null) return false;
        if (ReferenceEquals(this, o)) return true;
        return Equals(o as GroupModel);
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((GroupModel)obj);
    }

    public override int GetHashCode()
    {
        var hashCode = new HashCode();
        hashCode.Add(DtoId);
        hashCode.Add(Name);
        hashCode.Add(CuratorId);
        hashCode.Add(CuratorName);
        hashCode.Add(StartDate);
        hashCode.Add(EndDate);
        hashCode.Add(StudyForm);
        hashCode.Add(Course);
        hashCode.Add(Child);
        return hashCode.ToHashCode();
    }
}