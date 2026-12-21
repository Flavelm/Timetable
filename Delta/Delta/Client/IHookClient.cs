using Dto.Converters;
using Dto.Delta;

namespace Delta.Client;

public interface IHookClient
{
    public Task SendChangesAsync(IDto dto, CancellationToken cancellationToken);
}