using System;

namespace ControlzEx.Theming;

[Flags]
internal enum ThemeSyncMode
{
	DoNotSync = 0,
	SyncWithAppMode = 4,
	SyncWithAccent = 8,
	SyncWithHighContrast = 0x10,
	SyncAll = SyncWithAppMode | SyncWithAccent | SyncWithHighContrast
}
