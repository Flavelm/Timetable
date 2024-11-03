using System.Text.Json.Serialization;
using TimetableDto.Timetable;

namespace TimetableDto.Hook;

public class DifferenceList<T> : IUpdate
    where T : ITimetableDto
{
    [JsonIgnore] private readonly DtoType? _type;
    [JsonIgnore] private readonly List<T> _removed;
    [JsonIgnore] private readonly List<T> _added;

    public DifferenceList(DtoType? type, List<T>? removed = null, List<T>? added = null) : this()
    {
        _type = type;
        _removed = removed ?? new List<T>();
        _added = added ?? new List<T>();
    }

    public DifferenceList() { }

    [JsonPropertyName("type")]
    [JsonConverter(typeof(JsonStringEnumConverter<DtoType>))]
    public DtoType? Type
    {
        get => _type;
        init => _type = value; //required for deserialization
    }

    [JsonPropertyName("removed")]
    public List<T> Removed
    {
        get => _removed;
        init => _removed = value.ToList(); //required for deserialization
    }

    [JsonPropertyName("added")]
    public List<T> Added 
    {
        get => _added;
        init => _added = value.ToList(); //required for deserialization
    }
    
    public void Apply(DifferenceList<T> item)
    {
        if (item.Type != Type)
            throw new InvalidOperationException($"Cannot apply to difference lists of type {Type}.");
        //вернёт список элементов которые есть в _removed, но нет в item.Removed
        _removed.AddRange(item._removed.Except(_removed));
        _added.AddRange(item._added.Except(_added));
    }

    public DifferenceList<C> Cast<C>() where C : ITimetableDto
    {
        return new(
            _type,
            _added.Cast<C>().ToList(),
            _removed.Cast<C>().ToList()
        );
    }
}