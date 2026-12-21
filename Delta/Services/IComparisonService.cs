using Delta.Models;
using Dto.Converters;

namespace Delta.Services;

public interface IComparisonService
{
    Task<ComparisonResult<T>> CompareAsync<T, TH>(
        IAsyncEnumerable<T?> newItems,
        IAsyncEnumerable<T?> oldItems,
        Func<T?, TH?> keySelector,
        Func<TH, T> dtoSelector,
        CancellationToken cancellationToken = default)
        where T : IDto
        where TH : IEquatable<TH>;
}