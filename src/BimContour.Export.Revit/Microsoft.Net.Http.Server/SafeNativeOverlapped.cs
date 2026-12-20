using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace Microsoft.Net.Http.Server;

internal class SafeNativeOverlapped : SafeHandle
{
	internal static readonly SafeNativeOverlapped Zero = new SafeNativeOverlapped();

	private ThreadPoolBoundHandle _boundHandle;

	public override bool IsInvalid => handle == IntPtr.Zero;

	internal SafeNativeOverlapped()
		: base(IntPtr.Zero, ownsHandle: true)
	{
	}

	internal unsafe SafeNativeOverlapped(ThreadPoolBoundHandle boundHandle, NativeOverlapped* handle)
		: base(IntPtr.Zero, ownsHandle: true)
	{
		SetHandle((IntPtr)handle);
		_boundHandle = boundHandle;
	}

	public unsafe void ReinitializeNativeOverlapped()
	{
		IntPtr intPtr = handle;
		if (intPtr != IntPtr.Zero)
		{
			((NativeOverlapped*)(void*)intPtr)->InternalHigh = IntPtr.Zero;
			((NativeOverlapped*)(void*)intPtr)->InternalLow = IntPtr.Zero;
			((NativeOverlapped*)(void*)intPtr)->EventHandle = IntPtr.Zero;
		}
	}

	protected unsafe override bool ReleaseHandle()
	{
		IntPtr intPtr = Interlocked.Exchange(ref handle, IntPtr.Zero);
		if (intPtr != IntPtr.Zero && !NclUtilities.HasShutdownStarted)
		{
			_boundHandle.FreeNativeOverlapped((NativeOverlapped*)(void*)intPtr);
		}
		return true;
	}
}
