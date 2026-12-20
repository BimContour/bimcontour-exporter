using System;

namespace ControlzEx.Standard;

[Obsolete("Use this element with caution and only if you know what you are doing. It's only meant to be used internally by MahApps.Metro and Fluent.Ribbon. Breaking changes might occur anytime without prior warning.")]
internal enum SW
{
	HIDE = 0,
	SHOWNORMAL = 1,
	NORMAL = SHOWNORMAL,
	SHOWMINIMIZED = 2,
	SHOWMAXIMIZED = 3,
	MAXIMIZE = SHOWMAXIMIZED,
	SHOWNOACTIVATE = 4,
	SHOW = 5,
	MINIMIZE = 6,
	SHOWMINNOACTIVE = 7,
	SHOWNA = 8,
	RESTORE = 9,
	SHOWDEFAULT = 10,
	FORCEMINIMIZE = 11
}
