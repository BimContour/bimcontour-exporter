using System;
using System.Threading.Tasks;
using Nito.Disposables.Internals;

namespace Nito.Disposables;

internal abstract class SingleDisposable<T> : IDisposable
{
	private readonly BoundActionField<T> _context;

	private readonly TaskCompletionSource<object> _tcs = new TaskCompletionSource<object>();

	public bool IsDisposeStarted => _context.IsEmpty;

	public bool IsDisposed => _tcs.Task.IsCompleted;

	public bool IsDisposing
	{
		get
		{
			if (IsDisposeStarted)
			{
				return !IsDisposed;
			}
			return false;
		}
	}

	protected SingleDisposable(T context)
	{
		_context = new BoundActionField<T>(Dispose, context);
	}

	protected abstract void Dispose(T context);

	public void Dispose()
	{
		BoundActionField<T>.IBoundAction boundAction = _context.TryGetAndUnset();
		if (boundAction == null)
		{
			_tcs.Task.GetAwaiter().GetResult();
			return;
		}
		try
		{
			boundAction.Invoke();
		}
		finally
		{
			_tcs.TrySetResult(null);
		}
	}

	protected bool TryUpdateContext(Func<T, T> contextUpdater)
	{
		return _context.TryUpdateContext(contextUpdater);
	}
}
