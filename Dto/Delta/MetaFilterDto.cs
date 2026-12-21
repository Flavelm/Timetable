using System.Text.Json.Serialization;
using Dto.Converters;

namespace Dto.Delta;

public class MetaFilterDto : IFilter
{
    [JsonPropertyName(IDto.TypePropertyName)] public DtoType Type => DtoType.MetaFilter;
    [JsonPropertyName("filter_type")]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public DtoType FilterType { get; set; }
}