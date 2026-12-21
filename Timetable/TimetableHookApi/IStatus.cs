using Dto.Backend;

namespace TimetableHookApi;

public interface IStatus
{
    public BackendStatusDto Status { get; }
}