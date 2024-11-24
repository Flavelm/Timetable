using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using TimetableDto.Timetable;

namespace TimetableTelegramBot.Backend;

public interface IBackendResponseCache : IHostedService
{
    public ReadOnlyCollection<TimetableLessonDto> Timetable { get; }
    public ReadOnlyCollection<GroupDto> Groups { get; }
    public ReadOnlyCollection<TeacherDto> Teachers { get; }
    public ReadOnlyCollection<RoomDto> Rooms { get; }
    public ReadOnlyCollection<WeekDto> Weeks { get; }

    public Task RefreshCacheAsync(CancellationToken cancellationToken);
}