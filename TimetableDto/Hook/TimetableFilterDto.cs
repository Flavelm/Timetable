using System.Text.Json.Serialization;
using TimetableDto.Timetable;

namespace TimetableDto.Hook;

public class TimetableFilterDto
{
    [JsonPropertyName("group_id")] public int? GroupId { get; set; }
    [JsonPropertyName("room_id")] public int? RoomId { get; set; }
    [JsonPropertyName("teacher_id")] public int? TeacherId { get; set; }
    [JsonPropertyName("week")]  public WeekDto Week { get; set; }
}