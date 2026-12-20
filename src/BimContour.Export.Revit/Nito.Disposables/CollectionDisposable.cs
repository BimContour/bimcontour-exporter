using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Nito.Disposables.Internals;

namespace Nito.Disposables;

internal sealed class CollectionDisposable : SingleDisposable<ImmutableQueue<IDisposable>>
{
	public CollectionDisposable(params IDisposable?[] disposables)
		: this((IEnumerable<IDisposable?>)disposables)
	{
	}

	public CollectionDisposable(IEnumerable<IDisposable?> disposables)
		: base(ImmutableQueue.CreateRange(disposables.WhereNotNull()))
	{
	}

	protected override void Dispose(ImmutableQueue<IDisposable> context)
	{
		foreach (IDisposable item in context)
		{
			item?.Dispose();
		}
	}

	public void Add(IDisposable? disposable)
	{
		if (disposable != null && !TryUpdateContext((ImmutableQueue<IDisposable> x) => x.Enqueue(disposable)))
		{
			Dispose();
			disposable.Dispose();
		}
	}

	public static CollectionDisposable Create(params IDisposable?[] disposables)
	{
		return new CollectionDisposable(disposables);
	}

	public static CollectionDisposable Create(IEnumerable<IDisposable?> disposables)
	{
		return new CollectionDisposable(disposables);
	}
}
