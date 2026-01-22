using System.Collections;
using Dto.Timetable;

namespace Delta.Models;

public readonly struct DateRangeModel : IEquatable<DateRangeModel>, IEnumerable<DateOnly>
{
    private DateRangeModel(DateOnly startDate, DateOnly endDate)
    {
        StartDate = startDate;
        EndDate = endDate;
        Validate();
    }
    
    public DateRangeModel(string startDate, string endDate) : this(DateOnly.Parse(startDate), DateOnly.Parse(endDate)) { }
    public DateRangeModel(WeekDto dto) : this(DateOnly.Parse(dto.StartWeek), DateOnly.Parse(dto.EndWeek)) { }
    
    public DateOnly StartDate { get; }
    public DateOnly EndDate { get; }

    public void Validate()
    {
        if (StartDate == DateOnly.MinValue)
            throw new ArgumentException($"{nameof(StartDate)} is required!");
        if (EndDate == DateOnly.MinValue)
            throw new ArgumentException($"{nameof(EndDate)} is required!");
        if (StartDate > EndDate)
            throw new InvalidOperationException($"{nameof(StartDate)} is greater than {nameof(EndDate)}.");
    }
    
    public bool IsInRange(string date) => IsInRange(DateOnly.Parse(date));
    
    public bool IsInRange(DateOnly date)
    {
        return date >= StartDate && date <= EndDate;
    }

    public DateRangeModel Extend(DateRangeModel model) => new(
        model.StartDate > StartDate ? model.StartDate : StartDate,
        model.EndDate > EndDate ? model.EndDate : EndDate);

    public bool Equals(DateRangeModel other) => 
        StartDate.Equals(other.StartDate) && EndDate.Equals(other.EndDate);

    public IEnumerator<DateOnly> GetEnumerator() => new DateRangeEnumerator(this);

    public override bool Equals(object? obj) => obj is DateRangeModel other && Equals(other);
    public override int GetHashCode()
    {
        return HashCode.Combine(StartDate, EndDate);
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public static bool operator ==(DateRangeModel obj1, DateRangeModel obj2) => obj1.Equals(obj2);

    public static bool operator !=(DateRangeModel obj1, DateRangeModel obj2) => !(obj1 == obj2);

    private class DateRangeEnumerator(DateRangeModel range) : IEnumerator<DateOnly>
    {
        public DateOnly Current { get; private set; } = range.StartDate;

        object? IEnumerator.Current => Current;

        public bool MoveNext()
        {
            if (Current >= range.EndDate)
                return false;
            if (Current == default)
                Current = range.StartDate;
            Current = range.StartDate.AddDays(1);
            return true;
        }

        public void Reset()
        {
            Current = default;
        }

        public void Dispose() { }
    }
}