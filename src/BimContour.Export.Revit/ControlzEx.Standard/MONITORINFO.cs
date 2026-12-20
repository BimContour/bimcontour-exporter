using System;
using System.Runtime.InteropServices;

namespace ControlzEx.Standard;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
[Obsolete("Use this element with caution and only if you know what you are doing. It's only meant to be used internally by MahApps.Metro and Fluent.Ribbon. Breaking changes might occur anytime without prior warning.")]
internal struct MONITORINFO
{
	public int cbSize;

	public RECT rcMonitor;

	public RECT rcWork;

	[CLSCompliant(false)]
	public uint dwFlags;
}
