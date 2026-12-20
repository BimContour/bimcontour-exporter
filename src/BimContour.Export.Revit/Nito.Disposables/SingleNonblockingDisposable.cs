using System;
using Nito.Disposables.Internals;

namespace Nito.Disposables;

internal abstract class SingleNonblockingDisposable<T> : IDisposable
{
	private readonly BoundActionField<T> _context;

	public bool IsDisposed => _context.IsEmpty;

	protected SingleNonblockingDisposable(T context)
	{
		_context = new BoundActionField<T>(Dispose, context);
	}

	protected abstract void Dispose(T context);

	public void Dispose()
	{
		_context.TryGetAndUnset()?.Invoke();
	}

	protected bool TryUpdateContext(Func<T, T> contextUpdater)
	{
		return _context.TryUpdateContext(contextUpdater);
	}
}
