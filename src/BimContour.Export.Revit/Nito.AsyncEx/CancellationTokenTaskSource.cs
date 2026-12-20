using System;
using System.Threading;
using System.Threading.Tasks;

namespace Nito.AsyncEx;

internal sealed class CancellationTokenTaskSource<T> : IDisposable
{
	private readonly IDisposable? _registration;

	public Task<T> Task { get; private set; }

	public CancellationTokenTaskSource(CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			Task = System.Threading.Tasks.Task.FromCanceled<T>(cancellationToken);
			return;
		}
		TaskCompletionSource<T> tcs = new TaskCompletionSource<T>();
		_registration = cancellationToken.Register(() =>
		{
			tcs.TrySetCanceled(cancellationToken);
		}, useSynchronizationContext: false);
		Task = tcs.Task;
	}

	public void Dispose()
	{
		_registration?.Dispose();
	}
}
