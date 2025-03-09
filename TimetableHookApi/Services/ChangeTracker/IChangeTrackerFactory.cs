using TimetableHookApi.Client.Filter;
using TimetableHookApi.Models.ChangeTracker;

namespace TimetableHookApi.Services.ChangeTracker;

public interface IChangeTrackerFactory
{
    public ValueTask<IChangeTracker<T>> CreateAsync<T>(params IClientFilter[] filters) where T : IEquatable<T>;
}