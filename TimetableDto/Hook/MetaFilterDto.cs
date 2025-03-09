using System.Text.Json.Serialization;

namespace TimetableDto.Hook;

public class MetaFilterDto : IFilter
{
    [JsonPropertyName("type")] public DtoType Type { get; set; }
}