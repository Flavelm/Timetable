using System.Collections.ObjectModel;
using System.Text.Json.Serialization;
using TimetableDto.Timetable;

namespace TimetableDto.Hook;

public class DifferenceList<T>(DtoType? type, List<T>? removed = null, List<T>? added = null)
    : IUpdate where T : ITimetableDto
{
    [JsonIgnore] private readonly List<T> _removed = removed ?? new List<T>();
    [JsonIgnore] private readonly List<T> _added = added ?? new List<T>();

    public DtoType? Type { get; } = type;
    [JsonPropertyName("removed")] public ReadOnlyCollection<T> Removed => _removed.AsReadOnly();
    [JsonPropertyName("added")] public ReadOnlyCollection<T> Added => _added.AsReadOnly();
    
    public void Apply(DifferenceList<T> item)
    {
        if (item.Type != Type)
            throw new InvalidOperationException($"Cannot apply to difference lists of type {Type}.");
        //вернёт список элементов которые есть в _removed, но нет в item.Removed
        _removed.AddRange(item._removed.Cast<T>().Except(_removed));
        _added.AddRange(item._added.Cast<T>().Except(_added));
    }
}