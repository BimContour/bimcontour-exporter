using System;
using System.Threading;

namespace Nito.Disposables.Internals;

internal sealed class BoundActionField<T>
{
	public interface IBoundAction
	{
		void Invoke();
	}

	private sealed class BoundAction : IBoundAction
	{
		private readonly Action<T> _action;

		private readonly T _context;

		public BoundAction(Action<T> action, T context)
		{
			_action = action;
			_context = context;
		}

		public BoundAction(BoundAction originalBoundAction, Func<T, T> contextUpdater)
		{
			_action = originalBoundAction._action;
			_context = contextUpdater(originalBoundAction._context);
		}

		public void Invoke()
		{
			_action?.Invoke(_context);
		}
	}

	private BoundAction? _field;

	public bool IsEmpty => Interlocked.CompareExchange(ref _field, null, null) == null;

	public BoundActionField(Action<T> action, T context)
	{
		_field = new BoundAction(action, context);
	}

	public IBoundAction? TryGetAndUnset()
	{
		return Interlocked.Exchange(ref _field, null);
	}

	public bool TryUpdateContext(Func<T, T> contextUpdater)
	{
		if (contextUpdater == null)
		{
			throw new ArgumentNullException("contextUpdater");
		}
		BoundAction boundAction;
		BoundAction boundAction2;
		do
		{
			boundAction = Interlocked.CompareExchange(ref _field, _field, _field);
			if (boundAction == null)
			{
				return false;
			}
			BoundAction value = new BoundAction(boundAction, contextUpdater);
			boundAction2 = Interlocked.CompareExchange(ref _field, value, boundAction);
		}
		while (boundAction != boundAction2);
		return true;
	}
}
