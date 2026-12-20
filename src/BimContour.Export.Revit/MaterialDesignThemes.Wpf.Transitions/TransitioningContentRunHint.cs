using System;

namespace MaterialDesignThemes.Wpf.Transitions;

[Flags]
internal enum TransitioningContentRunHint
{
	Loaded = 1,
	IsVisibleChanged = 2,
	All = Loaded | IsVisibleChanged
}
