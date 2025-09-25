using System.Text.Json.Serialization;
using Dto.Converters;

namespace Dto.Gateway;

public class AboutResponseDto : IDto
{
    [JsonPropertyName(IDto.TypePropertyName)] 
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public DtoType Type => DtoType.About;
}