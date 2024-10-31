using System.Collections.ObjectModel;
using TimetableDto.Timetable;

namespace TimetableTelegramBot.Backend;

public interface IBackendResponseCache
{
    public ReadOnlyCollection<TimetableLessonDto> Timetable { get; }
    public ReadOnlyCollection<GroupDto> Groups { get; }
    public ReadOnlyCollection<TeacherDto> Teachers { get; }
    public ReadOnlyCollection<RoomDto> Rooms { get; }
    public ReadOnlyCollection<WeekDto> Weeks { get; }
}