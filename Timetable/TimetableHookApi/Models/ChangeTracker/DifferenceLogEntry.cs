namespace TimetableHookApi.Models.ChangeTracker;

public class DifferenceLogEntry
{
    public int Id { get; init; }
    public DateTime ReceivedAt { get; init; } = DateTime.UtcNow;
    public required string Difference { get; init; }
}