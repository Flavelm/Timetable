using TimetableHookApi.Client.Filter;

namespace TimetableHookApi.Services;

public interface IFilterPersistent
{
    public HashSet<IClientFilter> GetActiveFilters();
    //Filter, State
    public ValueTask<Dictionary<IClientFilter, List<T>>> Restore<T>(IEnumerable<IClientFilter> filters);
    //Filter, State
    public Task Store<T>(IDictionary<IClientFilter, List<T>> filter);
    public Task Activate(IEnumerable<IClientFilter> filter, bool action);
}