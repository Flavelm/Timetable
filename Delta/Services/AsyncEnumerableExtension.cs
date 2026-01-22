namespace Delta.Services;

public static class AsyncEnumerableExtension
{
    public static async Task<HashSet<TH>> ToHashSetAsync<T, TH>(this IAsyncEnumerable<T?> enumerable, Func<T?, TH?> convertToH, CancellationToken cancellationToken = default)
    {
        HashSet<TH> set = new();
        await foreach (var itemT in enumerable.WithCancellation(cancellationToken))
            if (convertToH(itemT) is {} itemH)
                set.Add(itemH);
        return set;
    }
}