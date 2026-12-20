using System;
using System.Threading;
using System.Threading.Tasks;
using Nito.Disposables;

namespace Nito.AsyncEx;

internal static class SemaphoreSlimExtensions
{
	private static async Task<IDisposable> DoLockAsync(SemaphoreSlim @this, CancellationToken cancellationToken)
	{
		await @this.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return Disposable.Create(() =>
		{
			@this.Release();
		});
	}

	public static AwaitableDisposable<IDisposable> LockAsync(this SemaphoreSlim @this, CancellationToken cancellationToken)
	{
		if (@this == null)
		{
			throw new ArgumentNullException("this");
		}
		return new AwaitableDisposable<IDisposable>(DoLockAsync(@this, cancellationToken));
	}

	public static AwaitableDisposable<IDisposable> LockAsync(this SemaphoreSlim @this)
	{
		return @this.LockAsync(CancellationToken.None);
	}

	public static IDisposable Lock(this SemaphoreSlim @this, CancellationToken cancellationToken)
	{
		if (@this == null)
		{
			throw new ArgumentNullException("this");
		}
		@this.Wait(cancellationToken);
		return Disposable.Create(() =>
		{
			@this.Release();
		});
	}

	public static IDisposable Lock(this SemaphoreSlim @this)
	{
		return @this.Lock(CancellationToken.None);
	}
}
