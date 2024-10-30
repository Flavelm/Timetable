using System.Text.Json.Serialization;
using TimetableDto.Hook;

namespace TimetableDto.Timetable;

public class WeekDto : ITimetableDto
{
    [JsonPropertyName("type")] public DtoType Type => DtoType.Week;
    [JsonPropertyName("start_week")] public string StartWeek { get; set; }
    [JsonPropertyName("end_week")] public string EndWeek { get; set; }

    public bool Equals(WeekDto? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return StartWeek == other.StartWeek
               && EndWeek == other.EndWeek;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((WeekDto)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(StartWeek, EndWeek);
    }
}

