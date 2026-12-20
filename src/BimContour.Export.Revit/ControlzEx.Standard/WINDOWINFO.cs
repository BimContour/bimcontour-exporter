using System;

namespace ControlzEx.Standard;

[Obsolete("Use this element with caution and only if you know what you are doing. It's only meant to be used internally by MahApps.Metro and Fluent.Ribbon. Breaking changes might occur anytime without prior warning.")]
internal struct WINDOWINFO
{
	public int cbSize;

	public RECT rcWindow;

	public RECT rcClient;

	public int dwStyle;

	public int dwExStyle;

	[CLSCompliant(false)]
	public uint dwWindowStatus;

	[CLSCompliant(false)]
	public uint cxWindowBorders;

	[CLSCompliant(false)]
	public uint cyWindowBorders;

	[CLSCompliant(false)]
	public ushort atomWindowType;

	[CLSCompliant(false)]
	public ushort wCreatorVersion;
}
