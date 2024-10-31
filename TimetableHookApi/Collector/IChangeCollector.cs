using System.Collections.ObjectModel;
using TimetableDto.Hook;
using TimetableDto.Timetable;

namespace TimetableHookApi.Collector;

public interface IChangeCollector
{
    public ReadOnlyCollection<TimetableLessonDto> Timetable { get; }
    public ReadOnlyCollection<GroupDto> Groups { get; }
    public ReadOnlyCollection<TeacherDto> Teachers { get; }
    public ReadOnlyCollection<RoomDto> Rooms { get; }
    public ReadOnlyCollection<WeekDto> Weeks { get; }
    public Task CollectChanges(CancellationToken cancellationToken);
}