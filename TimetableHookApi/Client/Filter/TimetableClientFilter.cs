using System.Globalization;
using System.Text;
using TimetableHookApi.DtoMapping;
using TimetableHookApi.Models.Abstracts;
using TimetableHookApi.Models.Timetable;

namespace TimetableHookApi.Client.Filter;

public readonly struct TimetableClientFilter : IClientFilter, IDtoTransformable, IEquatable<TimetableClientFilter>
{
    public bool IsDirectDto => true;
    public ModelMap? ReflectionMap => null;
    
    public int? GroupId { get; private init; }
    public int? RoomId { get; private init; }
    public int? TeacherId { get; private init; }
    public WeekModel Week { get; }
    
    private TimetableClientFilter(WeekModel weekModel)
    {
        Week = weekModel;
    }

    public void Validate()
    {
        if (Week is null)
            throw new InvalidOperationException("Week for filter is required!");
        if (GroupId != null && RoomId == null && TeacherId == null
            || GroupId == null && RoomId != null && TeacherId == null
            || GroupId == null && RoomId == null && TeacherId != null)
            return;
        throw new InvalidOperationException("Filters cannot be validated");
    }

    public object ToDirectDto() => this;
    
    public static TimetableClientFilter ByGroup(GroupModel group, WeekModel week) => ByGroup(group.DtoId, week);
    public static TimetableClientFilter ByGroup(int groupId, WeekModel week) =>
        new(week) { GroupId = groupId, RoomId = null, TeacherId = null };
    
    public static TimetableClientFilter ByRoom(RoomModel room, WeekModel week) => ByRoom(room.DtoId, week);
    public static TimetableClientFilter ByRoom(int roomId, WeekModel week) => 
        new(week) { GroupId = null, RoomId = roomId, TeacherId = null };
    
    public static TimetableClientFilter ByTeacher(TeacherModel teacher, WeekModel week) => ByTeacher(teacher.DtoId, week);
    public static TimetableClientFilter ByTeacher(int teacherId, WeekModel week) => 
        new(week) { GroupId = null, RoomId = null, TeacherId = teacherId };

    public bool Equals(TimetableClientFilter other)
    {
        return GroupId == other.GroupId 
               && RoomId == other.RoomId 
               && TeacherId == other.TeacherId 
               && Week.Equals(other.Week);
    }

    public bool Equals(IClientFilter? o) => o is TimetableClientFilter other && Equals(other);
    public override bool Equals(object? obj) => obj is TimetableClientFilter other && Equals(other);

    public override int GetHashCode()
    {
        return HashCode.Combine(GroupId, RoomId, TeacherId, Week);
    }
    
    private enum TimetableFilterType
    {
        Group = 0,
        Teacher = 1,
        Room = 2 
    }

    public string CacheKey
    {
        get
        {
            var sb = new StringBuilder($"{nameof(TimetableClientFilter)}-");

            string date = Week.StartWeek.ToString(CultureInfo.InvariantCulture);

            void Append(int type, int value)
            {
                sb.Append(type);
                sb.Append(IClientFilter.KeySeparator);
                sb.Append(value);
                sb.Append(IClientFilter.KeySeparator);
                sb.Append(date);
            }
            if (GroupId is { } gv)
                Append((int)TimetableFilterType.Group, gv);
            else if (TeacherId is { } tv)
                Append((int)TimetableFilterType.Teacher, tv);
            else if (RoomId is { } rv)
                Append((int)TimetableFilterType.Room, rv);
            return sb.ToString();
        }
    }
}