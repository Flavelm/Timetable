using TimetableDto.Timetable;
using TimetableHookApi.Collector.Models;

namespace TimetableHookApi.Client;

public readonly struct ClientFilter : IEquatable<ClientFilter>
{
    private ClientFilter(WeekDto weekDto)
    {
        WeekDto = weekDto;
    }
    
    public int? GroupId { get; private init; }
    public int? RoomId { get; private init; }
    public int? TeacherId { get; private init; }
    public string StartWeek => WeekDto.StartWeek;
    public WeekDto WeekDto { get; }

    public void Validate()
    {
        if (WeekDto is { StartWeek: null } or { EndWeek: null })
            throw new ArgumentException("Week for filter is required!", nameof(WeekDto));
        if (GroupId != null && RoomId == null && TeacherId == null
            || GroupId == null && RoomId != null && TeacherId == null
            || GroupId == null && RoomId == null && TeacherId != null)
            return;
        throw new ArgumentException("Filters cannot be validated", nameof(WeekDto));
    }

    public Func<TimetableLessonDto, bool> MakeFilter()
    {
        Validate();
        
        Func<TimetableLessonDto, bool> filterFunc;
        int? groupId = GroupId;
        int? teacherId = TeacherId;
        int? roomId = RoomId;
        if (GroupId is { })
            filterFunc = tld => tld.GroupId == groupId;
        else if (TeacherId is { })
            filterFunc = tld => tld.TeacherId == teacherId;
        else if (RoomId is { })
            filterFunc = tld => tld.RoomId == roomId;
        else 
            throw new ArgumentException("Filters cannot be validated", nameof(ClientFilter));
        DateRange filterDateRange = new DateRange(WeekDto);
        return dto => filterDateRange.IsInRange(DateOnly.Parse(dto.Date)) && filterFunc(dto);
    }
    
    public static ClientFilter ByGroup(GroupDto group, WeekDto week) => ByGroup(group.Id, week);
    public static ClientFilter ByGroup(int groupId, WeekDto week)
    {
        return new ClientFilter(week) { GroupId = groupId, RoomId = null, TeacherId = null };
    }
    
    public static ClientFilter ByRoom(RoomDto room, WeekDto week) => ByRoom(room.Id, week);
    public static ClientFilter ByRoom(int roomId, WeekDto week)
    {
        return new ClientFilter(week) { GroupId = null, RoomId = roomId, TeacherId = null };
    }
    public static ClientFilter ByTeacher(TeacherDto teacher, WeekDto week) => ByTeacher(teacher.Id, week);
    public static ClientFilter ByTeacher(int teacherId, WeekDto week)
    {
        return new ClientFilter(week) { GroupId = null, RoomId = null, TeacherId = teacherId };
    }

    public bool Equals(ClientFilter other)
    {
        return GroupId == other.GroupId 
               && RoomId == other.RoomId 
               && TeacherId == other.TeacherId 
               && WeekDto.Equals(other.WeekDto);
    }

    public override bool Equals(object? obj)
    {
        return obj is ClientFilter other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(GroupId, RoomId, TeacherId, WeekDto);
    }
}