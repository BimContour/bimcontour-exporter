using System;

namespace Nito.Disposables;

internal sealed class Disposable : SingleDisposable<Action>
{
	public Disposable(Action? dispose)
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

	public static Disposable Create(Action? dispose)
	{
		return new Disposable(dispose);
	}
}
