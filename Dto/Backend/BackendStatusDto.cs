using System.Text.Json.Serialization;

namespace Dto.Backend;

[Obsolete("Пока не знаю что с этим делать")]
public class BackendStatusDto
{ 
    [JsonPropertyName("status")] [JsonConverter(typeof(JsonStringEnumConverter))]
    public BackendStatus Status { get; set; }
    [JsonPropertyName("comment")] 
    public string? Comment { get; set; }
    
    public BackendStatusDto() {}

    public BackendStatusDto(BackendStatus status)
    {
        Status = status;
    }
}