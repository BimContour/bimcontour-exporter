using System.Threading.Tasks;

namespace System.Threading.Channels;

internal abstract class ChannelWriter<T>
{
	public virtual bool TryComplete(Exception? error = null)
	{
		return false;
	}

	public abstract bool TryWrite(T item);

	public abstract ValueTask<bool> WaitToWriteAsync(CancellationToken cancellationToken = default(CancellationToken));

	public virtual ValueTask WriteAsync(T item, CancellationToken cancellationToken = default(CancellationToken))
	{
		try
		{
			ValueTask result;
			if (cancellationToken.IsCancellationRequested)
			{
				result = new ValueTask(Task.FromCanceled<T>(cancellationToken));
			}
			else
			{
				result = (TryWrite(item) ? default(ValueTask) : WriteAsyncCore(item, cancellationToken));
			}
			return result;
		}
		catch (Exception exception)
		{
			return new ValueTask(Task.FromException(exception));
		}
	}

	private async ValueTask WriteAsyncCore(T? innerItem, CancellationToken ct)
	{
		while (await WaitToWriteAsync(ct).ConfigureAwait(continueOnCapturedContext: false))
		{
			if (TryWrite(innerItem))
			{
				return;
			}
		}
		throw ChannelUtilities.CreateInvalidCompletionException();
	}

	public void Complete(Exception? error = null)
	{
		if (!TryComplete(error))
		{
			throw ChannelUtilities.CreateInvalidCompletionException();
		}
	}
}
