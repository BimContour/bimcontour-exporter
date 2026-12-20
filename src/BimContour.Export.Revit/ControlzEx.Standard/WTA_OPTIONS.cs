using System;
using System.Runtime.InteropServices;

namespace ControlzEx.Standard;

[StructLayout(LayoutKind.Explicit)]
[Obsolete("Use this element with caution and only if you know what you are doing. It's only meant to be used internally by MahApps.Metro and Fluent.Ribbon. Breaking changes might occur anytime without prior warning.")]
internal struct WTA_OPTIONS
{
	[CLSCompliant(false)]
	public const uint Size = 8u;

	[FieldOffset(0)]
	[CLSCompliant(false)]
	public WTNCA dwFlags;

	[FieldOffset(4)]
	[CLSCompliant(false)]
	public WTNCA dwMask;
}
