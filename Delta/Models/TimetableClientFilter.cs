namespace Delta.Models;

public class TimetableClientFilter
{
    public int[]? GroupId { get; private init; }
    public int[]? RoomId { get; private init; }
    public int[]? TeacherId { get; private init; }
    public DateRangeModel? DateRange { get; private init; }
    
    private TimetableClientFilter(DateRangeModel dateRange) =>
        DateRange = dateRange;

    public void Validate()
    {
        if (DateRange is null)
            throw new InvalidOperationException("Week for filter is required!");
        DateRange.Value.Validate();
        if (GroupId != null && RoomId == null && TeacherId == null
            || GroupId == null && RoomId != null && TeacherId == null
            || GroupId == null && RoomId == null && TeacherId != null)
            return;
        throw new InvalidOperationException("Filters cannot be validated");
    }
    
    public bool Equals(TimetableClientFilter? other)
    {
        return other != null 
               && GroupId == other.GroupId 
               && RoomId == other.RoomId 
               && TeacherId == other.TeacherId 
               && DateRange.Equals(other.DateRange);
    }
    
    public static TimetableClientFilter ByGroup(int[] groupId, DateRangeModel date) =>
        new(date) { GroupId = groupId, RoomId = null, TeacherId = null };
    public static TimetableClientFilter ByRoom(int[] roomId, DateRangeModel date) => 
        new(date) { GroupId = null, RoomId = roomId, TeacherId = null };
    public static TimetableClientFilter ByTeacher(int[] teacherId, DateRangeModel date) => 
        new(date) { GroupId = null, RoomId = null, TeacherId = teacherId };
}