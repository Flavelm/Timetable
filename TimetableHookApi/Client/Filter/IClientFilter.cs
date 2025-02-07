using System.Text.Json.Serialization;
using TimetableHookApi.Models.Abstracts;

namespace TimetableHookApi.Client.Filter;

[JsonDerivedType(typeof(TimetableClientFilter), "timetable")]
[JsonDerivedType(typeof(MetaClientFilter), "meta")]
public interface IClientFilter : IEquatable<IClientFilter>
{
    protected const char KeySeparator = '-';
    public string CacheKey { get; }
}