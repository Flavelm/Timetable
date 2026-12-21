namespace Time.Service;

public interface IScriptProvider
{
    DateTime LastUpdateTime { get; }
    Task<string> GetScriptAsync();
    Task TryUpdateScriptAsync();
}