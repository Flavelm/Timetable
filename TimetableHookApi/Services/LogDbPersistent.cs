using System.Text.Json;
using TimetableHookApi.Contexts;
using TimetableHookApi.Models.ChangeTracker;

namespace TimetableHookApi.Services;

public class LogDbPersistent(DifferenceLogContext diffLog, IJsonSerializerOptions serializerOptions) : ILog
{
    private readonly Semaphore _lock = new(1, 1);
    
    public async Task Increment(IDifferenceList difference)
    {
        _lock.WaitOne();
        try
        {
            if (!difference.HasDifference)
                return;
            await diffLog.DifferenceLog.AddAsync(new DifferenceLogEntry
            {
                Difference = JsonSerializer.Serialize(difference, serializerOptions.Options)
            });
            await diffLog.SaveChangesAsync();
        }
        finally
        {
            _lock.Release();
        }
    }
}