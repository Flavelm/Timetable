using System.Text.Json.Serialization;
using Dto.Converters;

namespace Dto.Delta;

public class DifferenceList<T>(List<T>? removed = null, List<T>? added = null) : IDto where T : IDto
{
    //TODO Интересно, идея у конкурента - добавить сравнения полей. Можно добавить замещённые поля.
    [JsonPropertyName(IDto.TypePropertyName)] public DtoType Type => DtoType.DifferenceList;
    [JsonPropertyName("removed")] public List<T> Removed { get; init; } = removed ?? new List<T>();
    [JsonPropertyName("added")] public List<T> Added { get; init; } = added ?? new List<T>();

    public void Apply(DifferenceList<T> item)
    {
        //Вернёт список элементов которые есть в Removed, но нет в itemRemoved
        Removed.AddRange(item.Removed.Except(Removed));
        Added.AddRange(item.Added.Except(Added));
    }

    public DifferenceList<TC> Cast<TC>() where TC : IDto => new(
        Removed.Cast<TC>().ToList(),
        Added.Cast<TC>().ToList()
    );

    public DifferenceList<TC> Select<TC>(Func<T, TC> func) where TC : IDto => new(
        Removed.Select(func).ToList(),
        Added.Select(func).ToList()
    );
}