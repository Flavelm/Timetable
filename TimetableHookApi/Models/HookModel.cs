using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Http.Headers;
using System.Text.Json.Serialization;

namespace TimetableHookApi.Models;

[Table("Hook")]
public class HookModel
{
    public required Guid Id { get; set; } = Guid.NewGuid();
    public required Uri Url { get; set; }
    [MinLength(8)] [MaxLength(32)] public required string Secret { get; set; }
    
    [JsonIgnore] public HttpRequestMessage AsHttpRequest => new(HttpMethod.Post, Url)
    {
        Headers =
        {
            { "ApiKey", Secret }
        }
    };
}