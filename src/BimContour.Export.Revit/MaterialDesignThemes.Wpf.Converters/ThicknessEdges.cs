using System;

namespace MaterialDesignThemes.Wpf.Converters;

[Flags]
internal enum ThicknessEdges
{
	None = 0,
	Left = 1,
	Top = 2,
	Right = 4,
	Bottom = 8,
	All = Left | Top | Right | Bottom
}
