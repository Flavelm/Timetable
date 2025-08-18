using System.Globalization;
using Dto.Timetable;

namespace Hash;

public class Week(WeekDto dto) : Hashable, IEquatable<Week>
{
    public WeekDto Dto => dto;
    public DateOnly StartWeek { get; } = DateOnly.ParseExact(dto.StartWeek, "yyyy-MM-dd", CultureInfo.InvariantCulture);
    public DateOnly EndWeek { get; } = DateOnly.ParseExact(dto.EndWeek, "yyyy-MM-dd", CultureInfo.InvariantCulture);
    
    public bool Equals(Week? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return StartWeek.Equals(other.StartWeek) && EndWeek.Equals(other.EndWeek);
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((Week)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(StartWeek, EndWeek);
    }

    internal override void WriteTo(BinaryWriter writer)
    {
        if (StartWeek != default) writer.Write(StartWeek.ToString("O", CultureInfo.InvariantCulture));
        if (EndWeek != default) writer.Write(EndWeek.ToString("O", CultureInfo.InvariantCulture));
    }
}