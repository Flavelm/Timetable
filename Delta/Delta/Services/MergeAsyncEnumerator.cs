using System.Threading.Channels;

namespace Delta.Services;

public partial class MergeAsyncEnumerator<T> : IAsyncEnumerator<T>
{
    private readonly Channel<T> _channel;
    private readonly Task[] _readerTasks;
    public T Current { get; private set; }

    public MergeAsyncEnumerator(IAsyncEnumerable<T>[] sources)
    {
        var channel = Channel.CreateUnbounded<T>();
        _channel = channel;
        _readerTasks = new Task[sources.Length];
        
        for (int i = 0; i < sources.Length; i++)
        {
            var source = sources[i];
            _readerTasks[i] = ReadStreamAsync(source, channel.Writer);
        }

        Task.WhenAll(_readerTasks).ContinueWith(t => 
        {
            if (t.IsFaulted)
                _channel.Writer.TryComplete(t.Exception);
            else
                _channel.Writer.TryComplete();
        });
    }

    private async Task ReadStreamAsync(IAsyncEnumerable<T> source, ChannelWriter<T> writer)
    {
        try
        {
            await foreach (var item in source)
            {
                if (!writer.TryWrite(item))
                    break;
            }
        }
        catch (Exception ex)
        {
            writer.TryComplete(ex);
            throw;
        }
    }

    public async ValueTask<bool> MoveNextAsync()
    {
        while (await _channel.Reader.WaitToReadAsync())
        {
            if (_channel.Reader.TryRead(out var item))
            {
                Current = item;
                return true;
            }
        }
        return false;
    }

    public async ValueTask DisposeAsync()
    {
        _channel.Writer.TryComplete();
        
        if (_readerTasks.Length > 0)
        {
            try
            {
                await Task.WhenAll(_readerTasks).ConfigureAwait(false);
            }
            catch
            {
                //ignored
            }
        }
        
        Current = default!;
    }
}

public class MergeAsyncEnumerable<T>(IAsyncEnumerable<T>[] sources) : IAsyncEnumerable<T>
{
    public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = new())
    {
        return new MergeAsyncEnumerator<T>(sources);
    }
}