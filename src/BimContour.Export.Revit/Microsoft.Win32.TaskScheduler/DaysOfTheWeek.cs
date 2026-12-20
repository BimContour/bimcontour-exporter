using System;

namespace Microsoft.Win32.TaskScheduler;

[Flags]
internal enum DaysOfTheWeek : short
{
	Sunday = 1,
	Monday = 2,
	Tuesday = 4,
	Wednesday = 8,
	Thursday = 0x10,
	Friday = 0x20,
	Saturday = 0x40,
	AllDays = Sunday | Monday | Tuesday | Wednesday | Thursday | Friday | Saturday
}
