using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace Volo.Abp.Threading;

internal static class SemaphoreSlimExtensions
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static async ValueTask<IDisposable> LockAsync(this SemaphoreSlim semaphoreSlim)
	{
		await semaphoreSlim.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		return semaphoreSlim.GetDispose();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static async ValueTask<IDisposable> LockAsync(this SemaphoreSlim semaphoreSlim, CancellationToken cancellationToken)
	{
		await semaphoreSlim.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return semaphoreSlim.GetDispose();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static async ValueTask<IDisposable> LockAsync(this SemaphoreSlim semaphoreSlim, int millisecondsTimeout)
	{
		if (await semaphoreSlim.WaitAsync(millisecondsTimeout).ConfigureAwait(continueOnCapturedContext: false))
		{
			return semaphoreSlim.GetDispose();
		}
		throw new TimeoutException();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static async ValueTask<IDisposable> LockAsync(this SemaphoreSlim semaphoreSlim, int millisecondsTimeout, CancellationToken cancellationToken)
	{
		if (await semaphoreSlim.WaitAsync(millisecondsTimeout, cancellationToken).ConfigureAwait(continueOnCapturedContext: false))
		{
			return semaphoreSlim.GetDispose();
		}
		throw new TimeoutException();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static async ValueTask<IDisposable> LockAsync(this SemaphoreSlim semaphoreSlim, TimeSpan timeout)
	{
		if (await semaphoreSlim.WaitAsync(timeout).ConfigureAwait(continueOnCapturedContext: false))
		{
			return semaphoreSlim.GetDispose();
		}
		throw new TimeoutException();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static async ValueTask<IDisposable> LockAsync(this SemaphoreSlim semaphoreSlim, TimeSpan timeout, CancellationToken cancellationToken)
	{
		if (await semaphoreSlim.WaitAsync(timeout, cancellationToken).ConfigureAwait(continueOnCapturedContext: false))
		{
			return semaphoreSlim.GetDispose();
		}
		throw new TimeoutException();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IDisposable Lock(this SemaphoreSlim semaphoreSlim)
	{
		semaphoreSlim.Wait();
		return semaphoreSlim.GetDispose();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IDisposable Lock(this SemaphoreSlim semaphoreSlim, CancellationToken cancellationToken)
	{
		semaphoreSlim.Wait(cancellationToken);
		return semaphoreSlim.GetDispose();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IDisposable Lock(this SemaphoreSlim semaphoreSlim, int millisecondsTimeout)
	{
		if (semaphoreSlim.Wait(millisecondsTimeout))
		{
			return semaphoreSlim.GetDispose();
		}
		throw new TimeoutException();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IDisposable Lock(this SemaphoreSlim semaphoreSlim, int millisecondsTimeout, CancellationToken cancellationToken)
	{
		if (semaphoreSlim.Wait(millisecondsTimeout, cancellationToken))
		{
			return semaphoreSlim.GetDispose();
		}
		throw new TimeoutException();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IDisposable Lock(this SemaphoreSlim semaphoreSlim, TimeSpan timeout)
	{
		if (semaphoreSlim.Wait(timeout))
		{
			return semaphoreSlim.GetDispose();
		}
		throw new TimeoutException();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IDisposable Lock(this SemaphoreSlim semaphoreSlim, TimeSpan timeout, CancellationToken cancellationToken)
	{
		if (semaphoreSlim.Wait(timeout, cancellationToken))
		{
			return semaphoreSlim.GetDispose();
		}
		throw new TimeoutException();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static IDisposable GetDispose(this SemaphoreSlim semaphoreSlim)
	{
		return new DisposeAction<SemaphoreSlim>((SemaphoreSlim semaphoreSlim2) =>
		{
			semaphoreSlim2.Release();
		}, semaphoreSlim);
	}
}
