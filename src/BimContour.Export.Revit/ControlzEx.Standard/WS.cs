using System;

namespace ControlzEx.Standard;

[Obsolete("Use this element with caution and only if you know what you are doing. It's only meant to be used internally by MahApps.Metro and Fluent.Ribbon. Breaking changes might occur anytime without prior warning.")]
[Flags]
[CLSCompliant(false)]
internal enum WS : uint
{
	OVERLAPPED = 0u,
	POPUP = 0x80000000u,
	CHILD = 0x40000000u,
	MINIMIZE = 0x20000000u,
	VISIBLE = 0x10000000u,
	DISABLED = 0x8000000u,
	CLIPSIBLINGS = 0x4000000u,
	CLIPCHILDREN = 0x2000000u,
	MAXIMIZE = 0x1000000u,
	BORDER = 0x800000u,
	DLGFRAME = 0x400000u,
	VSCROLL = 0x200000u,
	HSCROLL = 0x100000u,
	SYSMENU = 0x80000u,
	THICKFRAME = 0x40000u,
	GROUP = 0x20000u,
	TABSTOP = 0x10000u,
	MINIMIZEBOX = GROUP,
	MAXIMIZEBOX = TABSTOP,
	CAPTION = BORDER | DLGFRAME,
	TILED = 0u,
	ICONIC = MINIMIZE,
	SIZEBOX = THICKFRAME,
	TILEDWINDOW = CAPTION | SYSMENU | THICKFRAME | GROUP | TABSTOP,
	OVERLAPPEDWINDOW = TILEDWINDOW,
	POPUPWINDOW = POPUP | BORDER | SYSMENU,
	CHILDWINDOW = CHILD
}
