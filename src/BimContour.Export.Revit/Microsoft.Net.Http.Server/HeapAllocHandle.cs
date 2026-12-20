using System;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.Net.Http.Server;

internal sealed class HeapAllocHandle : SafeHandleZeroOrMinusOneIsInvalid
{
	private static readonly IntPtr ProcessHeap = UnsafeNclNativeMethods.GetProcessHeap();

	private HeapAllocHandle()
		: base(ownsHandle: true)
	{
	}

	protected override bool ReleaseHandle()
	{
		return UnsafeNclNativeMethods.HeapFree(ProcessHeap, 0u, handle);
	}
}
