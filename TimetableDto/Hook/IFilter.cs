using System.Text.Json.Serialization;

namespace TimetableDto.Hook;

[JsonDerivedType(typeof(MetaFilterDto), "metadata")]
[JsonDerivedType(typeof(TimetableFilterDto), "timetable")]
public interface IFilter;