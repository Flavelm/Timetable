using Dto.Converters;
using Dto.Hook;

namespace Delta.Client;

public interface IHookClient
{
    public Task SendChangesAsync(IDto dto, CancellationToken cancellationToken);
}