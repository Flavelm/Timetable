using System.Text.Json.Serialization;
using Dto.Converters;
using Dto.Timetable;

namespace Dto.Hook;

public class TimetableFilterDto : IFilter
{
    public DtoType Type => DtoType.RoleFilter;
    [JsonPropertyName("group_id")] public int? GroupId { get; set; }
    [JsonPropertyName("room_id")] public int? RoomId { get; set; }
    [JsonPropertyName("teacher_id")] public int? TeacherId { get; set; }
    [JsonPropertyName("week")]  public WeekDto Week { get; set; }
}