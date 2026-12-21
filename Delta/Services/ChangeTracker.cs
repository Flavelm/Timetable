namespace Delta.Models;

public class ChangeTracker<T>(
    IEnumerable<T> newState, 
    IEnumerable<T> lastState)
    where T : IEquatable<T>
{
    public IEnumerable<T> Removed => lastState.Except(newState);
    public IEnumerable<T> Added => newState.Except(lastState);
}
