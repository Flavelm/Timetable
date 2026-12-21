using System.Collections.Concurrent;
using Jint;

namespace Time.Service.JsEngine;

public class EnginePool : IEngineProvider
{
    private readonly IScriptProvider _scriptSource;
    private readonly ILogger<EnginePool> _logger;
    private readonly SemaphoreSlim _semaphore;
    private readonly ConcurrentQueue<EngineState> _availableEngines;

    private bool _disposed;

    public EnginePool(
        ILogger<EnginePool> logger,
        IScriptProvider scriptSource,
        int poolSize = 5)
    {
        _scriptSource = scriptSource;
        _logger = logger;
        _semaphore = new SemaphoreSlim(poolSize, poolSize);
        _availableEngines = new ConcurrentQueue<EngineState>();

        for (int i = 0; i < poolSize; i++)
        {
            _availableEngines.Enqueue(CreateEngine().GetAwaiter().GetResult());
        }
    }

    private async ValueTask<EngineState> CreateEngine()
    {
        string script = await _scriptSource.GetScriptAsync();
        _logger.LogDebug("Creating new Jint Engine");
        var engine = new Engine();
        engine.SetValue("$", new Action<object>(_ => { }));
        engine.Execute(script);
        engine.Execute("function getTimeHelper(jsonAsStr) { return getTime(JSON.parse(jsonAsStr)); }");
        return new EngineState(engine, _scriptSource.LastUpdateTime);
    }

    private async Task<EngineState> PrepareEngine(EngineState engineState)
    {
        if (_scriptSource.LastUpdateTime > engineState.LastUpdateTime)
        {
            engineState.Engine.Dispose();
            return await CreateEngine();
        }
        return engineState;
    }

    public async ValueTask<EngineHandle> RentAsync(CancellationToken cancellationToken = default)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(EnginePool));

        await _semaphore.WaitAsync(cancellationToken).ConfigureAwait(false);

        EngineState? state;

        try
        {
            if (_availableEngines.TryDequeue(out state))
            {
                var updatedEngine = await PrepareEngine(state).ConfigureAwait(false);
                return new EngineHandle(this, updatedEngine.Engine, updatedEngine.LastUpdateTime);
            }
            else
            {
                throw new InvalidOperationException("London, верни движок!!!");
            }
        }
        catch
        {
            _semaphore.Release();
            throw;
        }
    }

    internal void ReturnEngine(Engine engine, DateTime lastUpdateTime)
    {
        if (_disposed) return;

        _availableEngines.Enqueue(new EngineState(engine, lastUpdateTime));
        _semaphore.Release();
    }

    public ValueTask DisposeAsync()
    {
        if (_disposed) return ValueTask.CompletedTask;
        _disposed = true;
        
        _semaphore.Dispose();

        while (_availableEngines.TryDequeue(out var state))
        {
            state.Engine.Dispose();
        }

        return ValueTask.CompletedTask;
    }
    
    private record EngineState(Engine Engine, DateTime LastUpdateTime);
}
