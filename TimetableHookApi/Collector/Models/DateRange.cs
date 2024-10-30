using TimetableDto.Timetable;

namespace TimetableHookApi.Collector.Models;

public class DateRange
{
    public DateRange(WeekDto dto) : this(dto.StartWeek, dto.EndWeek) {}

    public DateRange(string startDate, string endDate)
    {
        StartDate = DateOnly.Parse(startDate);
        EndDate = DateOnly.Parse(endDate);
    }

    public DateOnly StartDate { get; }
    public DateOnly EndDate { get; }

    public bool IsInRange(string date) => IsInRange(DateOnly.Parse(date));
    
    public bool IsInRange(DateOnly date)
    {
        return date >= StartDate && date <= EndDate;
    }
}