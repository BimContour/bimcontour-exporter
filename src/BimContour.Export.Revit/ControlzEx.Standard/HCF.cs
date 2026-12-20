using System;

namespace ControlzEx.Standard;

[Obsolete("Use this element with caution and only if you know what you are doing. It's only meant to be used internally by MahApps.Metro and Fluent.Ribbon. Breaking changes might occur anytime without prior warning.")]
[Flags]
internal enum HCF
{
	HIGHCONTRASTON = 1,
	AVAILABLE = 2,
	HOTKEYACTIVE = 4,
	CONFIRMHOTKEY = 8,
	HOTKEYSOUND = 0x10,
	INDICATOR = 0x20,
	HOTKEYAVAILABLE = 0x40
}
