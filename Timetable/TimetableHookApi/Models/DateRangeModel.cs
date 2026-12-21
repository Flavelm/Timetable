namespace TimetableHookApi.Models;

public class DateRangeModel
{
    public DateRangeModel(DateOnly startDate, DateOnly endDate)
    {
        StartDate = startDate;
        EndDate = endDate;
    }

    public DateRangeModel(string startDate, string endDate) : this(DateOnly.Parse(startDate), DateOnly.Parse(endDate)) { }
    
    public DateOnly StartDate { get; }
    public DateOnly EndDate { get; }

    public bool IsInRange(string date) => IsInRange(DateOnly.Parse(date));
    
    public bool IsInRange(DateOnly date)
    {
        return date >= StartDate && date <= EndDate;
    }
}