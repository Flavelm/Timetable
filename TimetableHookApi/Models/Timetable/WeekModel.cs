using System.Globalization;
using System.Text.Json.Serialization;
using TimetableDto.Timetable;
using TimetableHookApi.DtoMapping;
using TimetableHookApi.Models.Abstracts;

namespace TimetableHookApi.Models.Timetable;

public class WeekModel : ITimetableModel, IDtoTransformable, IEquatable<WeekModel>
{
    private bool _constructed;
    
    [JsonIgnore] public bool IsDirectDto => true;
    [JsonIgnore] public ModelMap? ReflectionMap => null;
    
    public DateOnly StartWeek { get; init; }
    public DateOnly EndWeek { get; init; }
    
    private void ThrowIf(bool constructed)
    {
        if (_constructed == constructed)
            throw new InvalidOperationException("Object already constructed");
    }

    public object ToDirectDto() => ToTypedDto();

    public WeekDto ToTypedDto()
    {
        ThrowIf(false);
        return new WeekDto
        {
            StartWeek = StartWeek.ToString("yyyy-MM-dd"),
            EndWeek = EndWeek.ToString("yyyy-MM-dd")
        };
    }
    
    public static WeekModel FromDto(WeekDto dto)
    {
        return new WeekModel
        {
            StartWeek = DateOnly.ParseExact(dto.StartWeek, "yyyy-MM-dd"),
            EndWeek = DateOnly.ParseExact(dto.EndWeek, "yyyy-MM-dd"),
            _constructed = true
        };
    }

    public bool Equals(WeekModel? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return StartWeek.Equals(other.StartWeek) && EndWeek.Equals(other.EndWeek);
    }

    public bool Equals(ITimetableModel? o)
    {
        return o is WeekModel other && StartWeek.Equals(other.StartWeek) && EndWeek.Equals(other.EndWeek);
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((WeekModel)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(StartWeek, EndWeek);
    }
}