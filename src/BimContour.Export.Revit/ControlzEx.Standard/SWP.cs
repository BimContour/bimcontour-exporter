using System;

namespace ControlzEx.Standard;

[Obsolete("Use this element with caution and only if you know what you are doing. It's only meant to be used internally by MahApps.Metro and Fluent.Ribbon. Breaking changes might occur anytime without prior warning.")]
[Flags]
[CLSCompliant(false)]
internal enum SWP : uint
{
	ASYNCWINDOWPOS = 0x4000u,
	DEFERERASE = 0x2000u,
	DRAWFRAME = 0x20u,
	FRAMECHANGED = DRAWFRAME,
	HIDEWINDOW = 0x80u,
	NOACTIVATE = 0x10u,
	NOCOPYBITS = 0x100u,
	NOMOVE = 2u,
	NOOWNERZORDER = 0x200u,
	NOREDRAW = 8u,
	NOREPOSITION = NOOWNERZORDER,
	NOSENDCHANGING = 0x400u,
	NOSIZE = 1u,
	NOZORDER = 4u,
	SHOWWINDOW = 0x40u,
	TOPMOST = NOACTIVATE | NOMOVE | NOOWNERZORDER | NOREDRAW | NOSENDCHANGING | NOSIZE
}
