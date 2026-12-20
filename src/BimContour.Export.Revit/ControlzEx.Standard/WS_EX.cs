using System;

namespace ControlzEx.Standard;

[Flags]
[Obsolete("Use this element with caution and only if you know what you are doing. It's only meant to be used internally by MahApps.Metro and Fluent.Ribbon. Breaking changes might occur anytime without prior warning.")]
[CLSCompliant(false)]
internal enum WS_EX : uint
{
	None = 0u,
	DLGMODALFRAME = 1u,
	NOPARENTNOTIFY = 4u,
	TOPMOST = 8u,
	ACCEPTFILES = 0x10u,
	TRANSPARENT = 0x20u,
	MDICHILD = 0x40u,
	TOOLWINDOW = 0x80u,
	WINDOWEDGE = 0x100u,
	CLIENTEDGE = 0x200u,
	CONTEXTHELP = 0x400u,
	RIGHT = 0x1000u,
	LEFT = 0u,
	RTLREADING = 0x2000u,
	LTRREADING = 0u,
	LEFTSCROLLBAR = 0x4000u,
	RIGHTSCROLLBAR = 0u,
	CONTROLPARENT = 0x10000u,
	STATICEDGE = 0x20000u,
	APPWINDOW = 0x40000u,
	LAYERED = 0x80000u,
	NOINHERITLAYOUT = 0x100000u,
	LAYOUTRTL = 0x400000u,
	COMPOSITED = 0x2000000u,
	NOACTIVATE = 0x8000000u,
	OVERLAPPEDWINDOW = WINDOWEDGE | CLIENTEDGE,
	PALETTEWINDOW = TOPMOST | TOOLWINDOW | WINDOWEDGE
}
