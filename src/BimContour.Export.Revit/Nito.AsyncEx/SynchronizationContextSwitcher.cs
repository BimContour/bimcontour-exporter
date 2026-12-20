using System;
using System.Threading;
using Nito.Disposables;

namespace Nito.AsyncEx;

internal sealed class SynchronizationContextSwitcher : SingleDisposable<object>
{
	private readonly SynchronizationContext? _oldContext;

	private SynchronizationContextSwitcher(SynchronizationContext? newContext)
		: base(new object())
	{
		_oldContext = SynchronizationContext.Current;
		SynchronizationContext.SetSynchronizationContext(newContext);
	}

	protected override void Dispose(object context)
	{
		SynchronizationContext.SetSynchronizationContext(_oldContext);
	}

	public static void NoContext(Action action)
	{
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		using (new SynchronizationContextSwitcher(null))
		{
			action();
		}
	}

	public static T NoContext<T>(Func<T> action)
	{
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		using (new SynchronizationContextSwitcher(null))
		{
			return action();
		}
	}

	public static void ApplyContext(SynchronizationContext context, Action action)
	{
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		using (new SynchronizationContextSwitcher(context))
		{
			action();
		}
	}

	public static T ApplyContext<T>(SynchronizationContext context, Func<T> action)
	{
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		using (new SynchronizationContextSwitcher(context))
		{
			return action();
		}
	}
}
