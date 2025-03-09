namespace TimetableHookApi.Models.ChangeTracker;

public class LastReceiveStateModel
{
    public string FilterCacheKey { get; init; }
    public bool IsActive { get; set; }
    public string? LastReceive { get; set; }
}