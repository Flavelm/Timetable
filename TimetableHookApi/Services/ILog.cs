using TimetableHookApi.Models.ChangeTracker;

namespace TimetableHookApi.Services;

public interface ILog
{
    public Task Increment(IDifferenceList difference);
}