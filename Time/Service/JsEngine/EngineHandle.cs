using Jint;

namespace Time.Service.JsEngine;

public sealed class EngineHandle : IEngineContext, IAsyncDisposable
{
    private Engine? _engine;
    private DateTime _lastUpdateTime;
    private readonly EnginePool _pool;
    private bool _returned;

    internal EngineHandle(EnginePool pool, Engine engine, DateTime lastUpdateTime)
    {
        _pool = pool;
        _engine = engine;
        _lastUpdateTime = lastUpdateTime;
    }

    public Engine Engine => 
        _engine ?? throw new ObjectDisposedException(nameof(EngineHandle), "Engine was already returned.");

    public DateTime LastUpdateTime => _lastUpdateTime;

    public ValueTask DisposeAsync()
    {
        if (_returned || _engine == null) return default;

        _pool.ReturnEngine(_engine, _lastUpdateTime);
        _returned = true;
        _engine = null;
        _lastUpdateTime = default;
        
        return default;
    }
}