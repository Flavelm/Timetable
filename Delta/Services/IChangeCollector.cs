using Delta.Models;

namespace Delta.Services;

public interface IChangeCollector
{
    public Task Collect(TimetableClientFilter? clientFilter = null, CancellationToken cancellationToken = default);
}