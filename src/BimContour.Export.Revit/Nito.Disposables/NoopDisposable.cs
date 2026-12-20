using System;

namespace Nito.Disposables;

internal sealed class NoopDisposable : IDisposable
{
	public static NoopDisposable Instance { get; } = new NoopDisposable();

	private NoopDisposable()
	{
	}

	public void Dispose()
	{
	}
}
