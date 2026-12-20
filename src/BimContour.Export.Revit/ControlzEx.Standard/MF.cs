using System;

namespace ControlzEx.Standard;

[Obsolete("Use this element with caution and only if you know what you are doing. It's only meant to be used internally by MahApps.Metro and Fluent.Ribbon. Breaking changes might occur anytime without prior warning.")]
[Flags]
[CLSCompliant(false)]
internal enum MF : uint
{
	DOES_NOT_EXIST = uint.MaxValue,
	ENABLED = ~DOES_NOT_EXIST,
	BYCOMMAND = ~DOES_NOT_EXIST,
	GRAYED = 1u,
	DISABLED = 2u
}
