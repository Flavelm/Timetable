using Time.Service.JsEngine;

namespace Time.Service;

public interface IEngineProvider
{
    ValueTask<EngineHandle> RentAsync(CancellationToken cancellationToken);
}