using System;

namespace ControlzEx.Standard;

[Obsolete("Use this element with caution and only if you know what you are doing. It's only meant to be used internally by MahApps.Metro and Fluent.Ribbon. Breaking changes might occur anytime without prior warning.")]
[Flags]
[CLSCompliant(false)]
internal enum WTNCA : uint
{
	NODRAWCAPTION = 1u,
	NODRAWICON = 2u,
	NOSYSMENU = 4u,
	NOMIRRORHELP = 8u,
	VALIDBITS = NODRAWCAPTION | NODRAWICON | NOSYSMENU | NOMIRRORHELP
}
