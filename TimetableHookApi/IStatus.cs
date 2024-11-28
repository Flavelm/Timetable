using TimetableDto.Backend;

namespace TimetableHookApi;

public interface IStatus
{
    public BackendStatusDto Status { get; }
}