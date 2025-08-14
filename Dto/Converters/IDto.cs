using System.Text.Json.Serialization;
using Dto.Hook;
using Dto.Timetable;

namespace Dto.Converters;

public interface IDto
{
    public const string TypePropertyName = "type";
    
    public static IDictionary<DtoType, Type> Dtos { get; } = new Dictionary<DtoType, Type>
    {
        { DtoType.Group, typeof(GroupDto) },
        { DtoType.Teacher, typeof(TeacherDto) },
        { DtoType.Room, typeof(RoomDto) },
        { DtoType.Week, typeof(WeekDto) },
        { DtoType.Timetable, typeof(LessonDto) },
        { DtoType.Lesson, typeof(LessonDto) },
        { DtoType.MetaFilter, typeof(MetaFilterDto) },
        { DtoType.RoleFilter, typeof(TimetableFilterDto) },
        { DtoType.DifferenceList, typeof(DifferenceList<>) }
    }.AsReadOnly();
    
    [JsonPropertyName(TypePropertyName)] 
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public DtoType Type { get; }
}