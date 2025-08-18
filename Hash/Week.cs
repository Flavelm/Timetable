using System.Globalization;
using Dto.Timetable;

namespace Hash;

public class Week(WeekDto dto) : IHashable
{
    public WeekDto Dto => dto;
    public DateOnly StartWeek { get; } = DateOnly.ParseExact(dto.StartWeek, "yyyy-MM-dd", CultureInfo.InvariantCulture);
    public DateOnly EndWeek { get; } = DateOnly.ParseExact(dto.EndWeek, "yyyy-MM-dd", CultureInfo.InvariantCulture);
    
    public void WriteTo(BinaryWriter writer)
    {
        if (StartWeek != default) writer.Write(StartWeek.ToString("O", CultureInfo.InvariantCulture));
        if (EndWeek != default) writer.Write(EndWeek.ToString("O", CultureInfo.InvariantCulture));
    }
}