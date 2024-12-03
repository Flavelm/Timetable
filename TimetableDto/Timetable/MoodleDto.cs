using System.Text.Json.Serialization;
using TimetableDto.Types;

namespace TimetableDto.Timetable;

public class MoodleDto : IEquatable<MoodleDto>
{
    [JsonPropertyName("type")]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public MoodleType Type { get; init; }
    [JsonPropertyName("url")] public string Url { get; init; }
    [JsonPropertyName("date")] public string Date { get; init; }
    [JsonPropertyName("time")] public string? Time { get; init; }

    public bool Equals(MoodleDto? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return ((Object)Type).Equals(other.Type) && Url == other.Url && Date == other.Date;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((MoodleDto)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Type, Url, Date);
    }
}