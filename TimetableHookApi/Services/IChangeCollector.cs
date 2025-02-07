using System.Collections.ObjectModel;
using TimetableDto.Timetable;
using TimetableHookApi.Client.Filter;
using TimetableHookApi.Models.ChangeTracker;
using TimetableHookApi.Models.Timetable;

namespace TimetableHookApi.Services;

public interface IChangeCollector
{
    public ReadOnlyCollection<LessonModel> Timetable { get; }
    public ReadOnlyCollection<GroupModel> Groups { get; }
    public ReadOnlyCollection<TeacherModel> Teachers { get; }
    public ReadOnlyCollection<RoomModel> Rooms { get; }
    public ReadOnlyCollection<WeekModel> Weeks { get; }
    public Task<List<IDifferenceList>> CollectChanges(TimetableClientFilter clientFilter, CancellationToken cancellationToken);
    public Task<List<IDifferenceList>> CollectAllChanges(CancellationToken cancellationToken);
}