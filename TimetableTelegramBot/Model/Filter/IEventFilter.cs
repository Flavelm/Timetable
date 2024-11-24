using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using TimetableDto.Hook;
using TimetableDto.Timetable;

namespace TimetableTelegramBot.Model.Filter;

public interface IEventFilter : IEquatable<IEventFilter>
{
    public DtoType Type { get; }

    public bool Filter(ITimetableDto dto);
    public byte[] ToBlob();

    private static ReadOnlyDictionary<byte, Func<byte[], IEventFilter>> _filters =
        new Dictionary<byte, Func<byte[], IEventFilter>>
            {
                { EventFilterByLesson.Id, EventFilterByLesson.Parse },
                { EventFilterByMeta.Id,   EventFilterByMeta.Parse   }
            }.AsReadOnly();
    
    public static IEventFilter Parse(byte[] blob)
    {
        _ = blob ?? throw new ArgumentNullException(nameof(blob));
        
        if (!_filters.TryGetValue(blob[0], out var filter))
            throw new FormatException($"Invalid event filter parser: {blob[0]}");
        
        return filter.Invoke(blob.Skip(1).ToArray());
    }
}