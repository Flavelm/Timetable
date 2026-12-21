using System.Text.Json.Serialization;
using Dto.Converters;
using Dto.Timetable;

namespace Dto.Delta;

public class TimetableFilterDto : IFilter
{
    [JsonPropertyName(IDto.TypePropertyName)] public DtoType Type => DtoType.RoleFilter;
    [JsonPropertyName("group_id")] public int? GroupId { get; set; }
    [JsonPropertyName("room_id")] public int? RoomId { get; set; }
    [JsonPropertyName("teacher_id")] public int? TeacherId { get; set; }
    [JsonPropertyName("week")]  public WeekDto Week { get; set; } //По идее, просто указывает начальную дату и конечную, отношения к неделе не имеет
}