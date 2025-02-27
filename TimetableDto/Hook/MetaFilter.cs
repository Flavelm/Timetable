using System.Text.Json.Serialization;

namespace TimetableDto.Hook;

public class MetaFilter : IFilter
{
    [JsonPropertyName("type")] public DtoType Type { get; }
}