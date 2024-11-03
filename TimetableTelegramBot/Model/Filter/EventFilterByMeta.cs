using TimetableDto.Hook;
using TimetableDto.Timetable;

namespace TimetableTelegramBot.Model.Filter;

public class EventFilterByMeta(DtoType type) : IEventFilter
{
    public const byte Id = 1;

    public DtoType Type { get; } = type;

    public Func<ITimetableDto, bool> Filter => dto => dto.Type == Type;

    public byte[] ToBlob()
    {
        return [Id, (byte)Type];
    }

    public static IEventFilter Parse(byte[] arg)
    {
        return new EventFilterByMeta((DtoType) arg[0]);
    }
}