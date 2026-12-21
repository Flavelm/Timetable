using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;
using Dto.Delta;
using Dto.Source;
using TimetableHookApi.DtoMapping;
using TimetableHookApi.Models.Abstracts;
using TimetableHookApi.Models.Timetable;
using WeekDto = Dto.Timetable.WeekDto;

namespace TimetableHookApi.Client.Filter;

public class TimetableClientFilter : IClientFilter, IDtoTransformable, IEquatable<TimetableClientFilter>
{
    private static readonly string KeyStart = new(nameof(TimetableClientFilter).Where(char.IsUpper).ToArray());
    
    [JsonIgnore] public bool IsDirectDto => true;
    [JsonIgnore] public ModelMap? ReflectionMap => null;
    
    public int? GroupId { get; private init; }
    public int? RoomId { get; private init; }
    public int? TeacherId { get; private init; }
    public WeekModel Week { get; private init; }
    public DateOnly Date => Week.StartWeek;
    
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

    public object ToDirectDto() => new TimetableFilterDto
    {
        GroupId = GroupId,
        TeacherId = TeacherId,
        RoomId = RoomId,
        Week = new WeekDto
        {
            EndWeek = Week.ToTypedDto().EndWeek,
            StartWeek = Week.ToTypedDto().StartWeek
        }
    };
    
    public bool Equals(TimetableClientFilter? other)
    {
        return other != null 
               && GroupId == other.GroupId 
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

    public string CacheKey => ToString();

    public override string ToString()
    {
        StringBuilder sb = new();
        
        sb.Append(KeyStart).Append(IClientFilter.KeySeparator);
        
        string startDate = Week.StartWeek.ToString(CultureInfo.InvariantCulture);
        string endDate = Week.EndWeek.ToString(CultureInfo.InvariantCulture);
        
        void Append(int type, int value)
        {
            sb.Append(type)
                .Append(IClientFilter.KeySeparator)
                .Append(value)
                .Append(IClientFilter.KeySeparator)
                .Append(startDate)
                .Append(IClientFilter.KeySeparator)
                .Append(endDate);
        }
        if (GroupId is { } gv)
            Append((int)TimetableFilterType.Group, gv);
        else if (TeacherId is { } tv)
            Append((int)TimetableFilterType.Teacher, tv);
        else if (RoomId is { } rv)
            Append((int)TimetableFilterType.Room, rv);
        return sb.ToString();
    }
    
    public static TimetableClientFilter FromString(string s)
    {
        if (s is null)
            throw new ArgumentNullException(nameof(s));

        var split = s.Split(IClientFilter.KeySeparator);
        if (split.Length != 5)
            throw new ArgumentOutOfRangeException(nameof(s), s, "The line is missing separators");
        if (split[0] != KeyStart)
            throw new FormatException($"String form must be '{KeyStart}-int:type-int:id-DateOnly:Date:InvariantCulture-DateOnly:Date:InvariantCulture' actual: {s}");
        try
        {
            TimetableFilterType type = Enum.Parse<TimetableFilterType>(split[1]);
            int value = int.Parse(split[2]);
            DateOnly startDate = DateOnly.Parse(split[3], CultureInfo.InvariantCulture);
            DateOnly endDate = DateOnly.Parse(split[4], CultureInfo.InvariantCulture);

            return new(new()
            {
                StartWeek = startDate,
                EndWeek = endDate
            })
            {
                GroupId = type == TimetableFilterType.Group ? value : null,
                TeacherId = type == TimetableFilterType.Teacher ? value : null,
                RoomId = type == TimetableFilterType.Room ? value : null
            };
        }
        catch (Exception e)
        {
            throw new FormatException("String form must be '{int:type}-{int:id}-{DateOnly:Date:InvariantCulture}'", e);
        }
    }
    
    public static TimetableClientFilter FromDto(TimetableFilterDto dto)
    {
        var r = new TimetableClientFilter(WeekModel.FromDto(new Dto.Source.WeekDto
        {
            EndWeek = dto.Week.EndWeek,
            StartWeek = dto.Week.StartWeek
        }))
        {
            GroupId = dto.GroupId,
            TeacherId = dto.TeacherId,
            RoomId = dto.RoomId
        };
        r.Validate();
        return r;
    }
    
    public static TimetableClientFilter ByGroup(GroupModel group, WeekModel week) => ByGroup(group.DtoId, week);
    public static TimetableClientFilter ByGroup(int groupId, WeekModel week) =>
        new(week) { GroupId = groupId, RoomId = null, TeacherId = null };
    
    public static TimetableClientFilter ByRoom(RoomModel room, WeekModel week) => ByRoom(room.DtoId, week);
    public static TimetableClientFilter ByRoom(int roomId, WeekModel week) => 
        new(week) { GroupId = null, RoomId = roomId, TeacherId = null };
    
    public static TimetableClientFilter ByTeacher(TeacherModel teacher, WeekModel week) => ByTeacher(teacher.DtoId, week);
    public static TimetableClientFilter ByTeacher(int teacherId, WeekModel week) => 
        new(week) { GroupId = null, RoomId = null, TeacherId = teacherId };

}