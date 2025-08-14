using System.Text.Json.Serialization;
using Dto.Converters;

namespace Dto.Hook;

public class MetaFilterDto : IFilter
{
    public DtoType Type => DtoType.MetaFilter;
    [JsonPropertyName("filter_type")]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public DtoType FilterType { get; set; }
}