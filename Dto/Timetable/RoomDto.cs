using System.Text.Json.Serialization;
using Dto.Converters;

namespace Dto.Timetable;

public class RoomDto : ITimetableDto, INameable
{
    [JsonPropertyName("type")] public DtoType Type => DtoType.Room;
    [JsonPropertyName("id")] public int Id { get; init; }
    [JsonPropertyName("name")] public string Name { get; init; }
    [JsonPropertyName("capacity")] public int? Capacity { get; init; }
    [JsonPropertyName("note")] public string? Note { get; init; }
}

