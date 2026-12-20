using System;

namespace MahApps.Metro.Controls;

[Flags]
internal enum OverlayBehavior
{
	Never = 0,
	Flyouts = 1,
	HiddenTitleBar = 2,
	Always = Flyouts | HiddenTitleBar
}
