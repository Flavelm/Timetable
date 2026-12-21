using System.Text.Json.Serialization;

namespace Dto.Timetable;

public interface IIdentifiable
{
    /// <summary>
    /// The field represents the internal ID of an object in the system
    /// NEVER used for Hash
    /// <remarks>Internal id is of type System.Guid at runtime, but for JSON it is a string</remarks>
    /// </summary>
    [JsonPropertyName("internal_id")] public string? InternalId { get; init; }
}