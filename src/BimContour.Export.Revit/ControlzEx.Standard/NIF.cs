using System;

namespace ControlzEx.Standard;

[Obsolete("Use this element with caution and only if you know what you are doing. It's only meant to be used internally by MahApps.Metro and Fluent.Ribbon. Breaking changes might occur anytime without prior warning.")]
[Flags]
[CLSCompliant(false)]
internal enum NIF : uint
{
	MESSAGE = 1u,
	ICON = 2u,
	TIP = 4u,
	STATE = 8u,
	INFO = 0x10u,
	GUID = 0x20u,
	REALTIME = 0x40u,
	SHOWTIP = 0x80u,
	XP_MASK = MESSAGE | ICON | STATE | INFO | GUID,
	VISTA_MASK = XP_MASK | REALTIME | SHOWTIP
}
