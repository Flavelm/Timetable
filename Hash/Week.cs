using System.Globalization;
using Dto.Timetable;

namespace Hash.Timetable;

public class Week(WeekDto dto) //TODO Хз пока, что с этим чудом делать
{
    public WeekDto Dto => dto;
    public DateOnly StartWeek { get; } = DateOnly.ParseExact(dto.StartWeek, "yyyy-MM-dd", CultureInfo.InvariantCulture);
    public DateOnly EndWeek { get; } = DateOnly.ParseExact(dto.EndWeek, "yyyy-MM-dd", CultureInfo.InvariantCulture);
}