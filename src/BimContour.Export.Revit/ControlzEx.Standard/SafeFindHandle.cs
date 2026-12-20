using System;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace ControlzEx.Standard;

[Obsolete("Use this element with caution and only if you know what you are doing. It's only meant to be used internally by MahApps.Metro and Fluent.Ribbon. Breaking changes might occur anytime without prior warning.")]
internal sealed class SafeFindHandle : SafeHandleZeroOrMinusOneIsInvalid
{
	[SecurityCritical]
	private SafeFindHandle()
		: base(ownsHandle: true)
	{
	}

	protected override bool ReleaseHandle()
	{
		return NativeMethods.FindClose(handle);
	}
}
