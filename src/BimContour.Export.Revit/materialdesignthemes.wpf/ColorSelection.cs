using System;

namespace MaterialDesignThemes.Wpf;

[Flags]
internal enum ColorSelection
{
	None = 0,
	Primary = 1,
	Secondary = 2,
	All = Primary | Secondary
}
