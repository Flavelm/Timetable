using TimetableDto.Hook;

namespace TimetableHookApi.Client.Filter;

public static class DtoTypeExtesions
{
    public static byte ToNumber(this DtoType dtoType)
    {
        return (byte)dtoType;
    }
}
