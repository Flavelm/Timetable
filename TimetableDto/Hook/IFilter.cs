using System.Text.Json.Serialization;

namespace TimetableDto.Hook;

[JsonDerivedType(typeof(MetaFilter), "metadata")]
[JsonDerivedType(typeof(TimetableFilterDto), "timetable")]
public interface IFilter;