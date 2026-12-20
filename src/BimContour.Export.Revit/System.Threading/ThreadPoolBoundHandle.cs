using System.Runtime.InteropServices;

namespace System.Threading;

internal sealed class ThreadPoolBoundHandle : IDisposable
{
	private readonly SafeHandle _handle;

	private bool _isDisposed;

	public SafeHandle Handle => _handle;

	private ThreadPoolBoundHandle(SafeHandle handle)
	{
		_handle = handle;
	}

	public static ThreadPoolBoundHandle BindHandle(SafeHandle handle)
	{
		if (handle == null)
		{
			throw new ArgumentNullException("handle");
		}
		if (handle.IsClosed || handle.IsInvalid)
		{
			throw new ArgumentException("Invalid Handle", "handle");
		}
		try
		{
			ThreadPool.BindHandle(handle);
		}
		catch (Exception ex)
		{
			if (ex.HResult == -2147024890)
			{
				throw new ArgumentException("Invalid Handle", "handle");
			}
			if (ex.HResult == -2147024809)
			{
				throw new ArgumentException("Already Bound", "handle");
			}
			throw;
		}
		return new ThreadPoolBoundHandle(handle);
	}

	public unsafe NativeOverlapped* AllocateNativeOverlapped(IOCompletionCallback callback, object state, object pinData)
	{
		if (callback == null)
		{
			throw new ArgumentNullException("callback");
		}
		EnsureNotDisposed();
		return new ThreadPoolBoundHandleOverlapped(callback, state, pinData, null)
		{
			_boundHandle = this
		}._nativeOverlapped;
	}

	public unsafe NativeOverlapped* AllocateNativeOverlapped(PreAllocatedOverlapped preAllocated)
	{
		if (preAllocated == null)
		{
			throw new ArgumentNullException("preAllocated");
		}
		EnsureNotDisposed();
		preAllocated.AddRef();
		try
		{
			ThreadPoolBoundHandleOverlapped overlapped = preAllocated._overlapped;
			if (overlapped._boundHandle != null)
			{
				throw new ArgumentException("Already Allocated", "preAllocated");
			}
			overlapped._boundHandle = this;
			return overlapped._nativeOverlapped;
		}
		catch
		{
			preAllocated.Release();
			throw;
		}
	}

	public unsafe void FreeNativeOverlapped(NativeOverlapped* overlapped)
	{
		if (overlapped == null)
		{
			throw new ArgumentNullException("overlapped");
		}
		ThreadPoolBoundHandleOverlapped overlappedWrapper = GetOverlappedWrapper(overlapped, this);
		if (overlappedWrapper._boundHandle != this)
		{
			throw new ArgumentException("Wrong bound handle", "overlapped");
		}
		if (overlappedWrapper._preAllocated != null)
		{
			overlappedWrapper._preAllocated.Release();
		}
		else
		{
			Overlapped.Free(overlapped);
		}
	}

	public unsafe static object GetNativeOverlappedState(NativeOverlapped* overlapped)
	{
		if (overlapped == null)
		{
			throw new ArgumentNullException("overlapped");
		}
		return GetOverlappedWrapper(overlapped, null)._userState;
	}

	private unsafe static ThreadPoolBoundHandleOverlapped GetOverlappedWrapper(NativeOverlapped* overlapped, ThreadPoolBoundHandle expectedBoundHandle)
	{
		try
		{
			return (ThreadPoolBoundHandleOverlapped)Overlapped.Unpack(overlapped);
		}
		catch (NullReferenceException innerException)
		{
			throw new ArgumentException("Already freed", "overlapped", innerException);
		}
	}

	public void Dispose()
	{
		_isDisposed = true;
	}

	private void EnsureNotDisposed()
	{
		if (_isDisposed)
		{
			throw new ObjectDisposedException(GetType().ToString());
		}
	}
}
