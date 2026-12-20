using System;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.Net.Http.Server;

internal sealed class SafeLocalMemHandle : SafeHandleZeroOrMinusOneIsInvalid
{
	internal SafeLocalMemHandle()
		: base(ownsHandle: true)
	{
	}

	internal SafeLocalMemHandle(IntPtr existingHandle, bool ownsHandle)
		: base(ownsHandle)
	{
		SetHandle(existingHandle);
	}

	protected override bool ReleaseHandle()
	{
		return UnsafeNclNativeMethods.SafeNetHandles.LocalFree(handle) == IntPtr.Zero;
	}
}
