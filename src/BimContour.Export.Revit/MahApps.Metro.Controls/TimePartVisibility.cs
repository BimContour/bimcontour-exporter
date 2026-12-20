using System;

namespace MahApps.Metro.Controls;

[Flags]
internal enum TimePartVisibility
{
	Hour = 2,
	Minute = 4,
	Second = 8,
	HourMinute = Hour | Minute,
	All = HourMinute | Second
}
