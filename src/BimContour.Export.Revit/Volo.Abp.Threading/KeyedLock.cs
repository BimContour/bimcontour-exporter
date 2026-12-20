using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Volo.Abp.Threading;

internal static class KeyedLock
{
	private sealed class RefCounted<T>(T value)
	{
		public int RefCount { get; set; } = 1;

		public T Value { get; } = value;
	}

	private sealed class Releaser(object key) : IDisposable
	{
		private int _disposed;

		public void Dispose()
		{
			if (Interlocked.Exchange(ref _disposed, 1) == 1)
			{
				return;
			}
			bool flag = false;
			RefCounted<SemaphoreSlim> value;
			lock (SemaphoreSlims)
			{
				if (!SemaphoreSlims.TryGetValue(key, out value))
				{
					return;
				}
				RefCounted<SemaphoreSlim> refCounted = value;
				int refCount = refCounted.RefCount - 1;
				refCounted.RefCount = refCount;
				if (value.RefCount == 0)
				{
					SemaphoreSlims.Remove(key);
					flag = true;
				}
			}
			if (flag)
			{
				value.Value.Dispose();
			}
			else
			{
				value.Value.Release();
			}
		}
	}

	private static readonly Dictionary<object, RefCounted<SemaphoreSlim>> SemaphoreSlims = new Dictionary<object, RefCounted<SemaphoreSlim>>();

	public static async Task<IDisposable> LockAsync(object key)
	{
		Check.NotNull(key, "key");
		return await LockAsync(key, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
	}

	public static async Task<IDisposable> LockAsync(object key, CancellationToken cancellationToken)
	{
		Check.NotNull(key, "key");
		SemaphoreSlim orCreate = GetOrCreate(key);
		try
		{
			await orCreate.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException)
		{
			DecrementRefAndMaybeRemove(key)?.Dispose();
			throw;
		}
		return new Releaser(key);
	}

	public static async Task<IDisposable?> TryLockAsync(object key)
	{
		Check.NotNull(key, "key");
		return await TryLockAsync(key, default, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
	}

	public static async Task<IDisposable?> TryLockAsync(object key, TimeSpan timeout, CancellationToken cancellationToken = default(CancellationToken))
	{
		Check.NotNull(key, "key");
		SemaphoreSlim orCreate = GetOrCreate(key);
		bool flag;
		try
		{
			flag = ((!(timeout == default(TimeSpan))) ? (await orCreate.WaitAsync(timeout, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)) : (await orCreate.WaitAsync(0, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)));
		}
		catch (OperationCanceledException)
		{
			DecrementRefAndMaybeRemove(key)?.Dispose();
			throw;
		}
		if (flag)
		{
			return new Releaser(key);
		}
		DecrementRefAndMaybeRemove(key)?.Dispose();
		return null;
	}

	private static SemaphoreSlim GetOrCreate(object key)
	{
		RefCounted<SemaphoreSlim> value;
		lock (SemaphoreSlims)
		{
			if (SemaphoreSlims.TryGetValue(key, out value))
			{
				RefCounted<SemaphoreSlim> refCounted = value;
				int refCount = refCounted.RefCount + 1;
				refCounted.RefCount = refCount;
			}
			else
			{
				value = new RefCounted<SemaphoreSlim>(new SemaphoreSlim(1, 1));
				SemaphoreSlims[key] = value;
			}
		}
		return value.Value;
	}

	private static SemaphoreSlim? DecrementRefAndMaybeRemove(object key)
	{
		RefCounted<SemaphoreSlim> refCounted = null;
		lock (SemaphoreSlims)
		{
			if (SemaphoreSlims.TryGetValue(key, out RefCounted<SemaphoreSlim> value))
			{
				RefCounted<SemaphoreSlim> refCounted2 = value;
				int refCount = refCounted2.RefCount - 1;
				refCounted2.RefCount = refCount;
				if (value.RefCount == 0)
				{
					SemaphoreSlims.Remove(key);
					refCounted = value;
				}
			}
		}
		return refCounted?.Value;
	}
}
