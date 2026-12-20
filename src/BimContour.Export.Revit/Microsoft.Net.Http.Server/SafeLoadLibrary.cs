using Microsoft.Win32.SafeHandles;

namespace Microsoft.Net.Http.Server;

internal sealed class SafeLoadLibrary : SafeHandleZeroOrMinusOneIsInvalid
{
	private const string KERNEL32 = "kernel32.dll";

	public static readonly SafeLoadLibrary Zero = new SafeLoadLibrary(ownsHandle: false);

	private SafeLoadLibrary()
		: base(ownsHandle: true)
	{
	}

	private SafeLoadLibrary(bool ownsHandle)
		: base(ownsHandle)
	{
	}

	public unsafe static SafeLoadLibrary LoadLibraryEx(string library)
	{
		SafeLoadLibrary safeLoadLibrary = UnsafeNclNativeMethods.SafeNetHandles.LoadLibraryExW(library, null, 0u);
		if (safeLoadLibrary.IsInvalid)
		{
			safeLoadLibrary.SetHandleAsInvalid();
		}
		return safeLoadLibrary;
	}

	protected override bool ReleaseHandle()
	{
		return UnsafeNclNativeMethods.SafeNetHandles.FreeLibrary(handle);
	}
}
