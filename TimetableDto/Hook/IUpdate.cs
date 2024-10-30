using System.Text.Json.Serialization;
using TimetableDto.Timetable;

namespace TimetableDto.Hook;

[JsonDerivedType(typeof(DifferenceList<ITimetableDto>))]
public interface IUpdate
{
    [JsonPropertyName("type")] public DtoType? Type { get; }
}