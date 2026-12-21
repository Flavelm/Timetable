using Delta.Models;
using Dto.Converters;
using Dto.Delta;

namespace Delta.Services;

public class ComparisonService : IComparisonService
{
    public async Task<ComparisonResult<T>> CompareAsync<T, TH>(
        IAsyncEnumerable<T?> newT,
        IAsyncEnumerable<T?> oldT,
        Func<T?, TH?> getH,
        Func<TH, T> getT,
        CancellationToken cancellationToken = default)
        where T : IDto
        where TH : IEquatable<TH>
    {
        Task<HashSet<TH>> newSetTask = newT.ToHashSetAsync(getH, cancellationToken);
        Task<HashSet<TH>> oldSetTask = oldT.ToHashSetAsync(getH, cancellationToken);

        if (cancellationToken.IsCancellationRequested)
            throw new OperationCanceledException(cancellationToken);
        
        HashSet<TH> newSet = await newSetTask;
        HashSet<TH> oldSet = await oldSetTask;
        
        ChangeTracker<TH> tracker = new ChangeTracker<TH>(newSet, oldSet); 
        
        return new ComparisonResult<T>(
            newSet.Select(getT).ToList(),
            oldSet.Select(getT).ToList(),
            new DifferenceList<T>(
                tracker.Removed.Select(getT).ToList(),
                tracker.Added.Select(getT).ToList()
            )
        );
    }
}