using System;

namespace Nito.Disposables;

internal sealed class AnonymousDisposable : SingleDisposable<Action>
{
	public AnonymousDisposable(Action? dispose)
		: base(dispose)
	{
	}

	protected override void Dispose(Action? context)
	{
		context?.Invoke();
	}

	public void Add(Action? dispose)
	{
		if (dispose != null && !TryUpdateContext((Action x) => (Action)Delegate.Combine(x, dispose)))
		{
			Dispose();
			dispose();
		}
	}

	public static AnonymousDisposable Create(Action? dispose)
	{
		return new AnonymousDisposable(dispose);
	}
}
