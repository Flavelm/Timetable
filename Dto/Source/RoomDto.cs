using System.Text.Json.Serialization;
using Dto.Converters;

namespace Dto.Source;

public class RoomDto : IDto
{
    [JsonPropertyName(IDto.TypePropertyName)] public DtoType Type => DtoType.SourceRoom;
    [JsonPropertyName("id")] public int Id { get; init; }
    [JsonPropertyName("name")] public string Name { get; init; }
    [JsonPropertyName("capacity")] public int? Capacity { get; init; }
    [JsonPropertyName("note")] public string? Note { get; init; }
}

