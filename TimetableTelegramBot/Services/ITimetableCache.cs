using TimetableDto.Timetable;

namespace TimetableTelegramBot.Services;

public interface ITimetableCache
{
    public IEnumerable<GroupDto> Groups { get; }
    public IEnumerable<TeacherDto> Teachers { get; }
    public IEnumerable<RoomDto> Rooms { get; }
    public IEnumerable<WeekDto> Weeks { get; }
    public Task RefreshCacheIfNeeded();
}