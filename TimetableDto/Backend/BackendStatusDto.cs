using System.Text.Json.Serialization;

namespace TimetableDto.Backend;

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