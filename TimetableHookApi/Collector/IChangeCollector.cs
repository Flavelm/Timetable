using System.Collections.ObjectModel;
using TimetableDto.Hook;
using TimetableDto.Timetable;

namespace TimetableHookApi.Collector;

public interface IChangeCollector
{
    public ReadOnlyCollection<TimetableLessonDto> Timetable { get; }
    public Task CollectChanges(CancellationToken cancellationToken);
}