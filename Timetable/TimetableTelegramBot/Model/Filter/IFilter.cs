using System.Collections.ObjectModel;
using Dto.Converters;
using Dto.Delta;
using Dto.Timetable;

namespace TimetableTelegramBot.Model.Filter;

public interface IFilter : IEquatable<IFilter>
{
    public DtoType Type { get; }

    public bool Filter(ITimetableDto dto);
    public byte[] ToBlob();

    private static ReadOnlyDictionary<byte, Func<byte[], IFilter>> _filters =
        new Dictionary<byte, Func<byte[], IFilter>>
            {
                { FilterByRole.Id, FilterByRole.Parse },
                { FilterByMeta.Id,   FilterByMeta.Parse   }
            }.AsReadOnly();
    
    public static IFilter Parse(byte[] blob)
    {
        _ = blob ?? throw new ArgumentNullException(nameof(blob));
        
        if (!_filters.TryGetValue(blob[0], out var filter))
            throw new FormatException($"Invalid event filter parser: {blob[0]}");
        
        return filter.Invoke(blob.Skip(1).ToArray());
    }
}
