using System;

namespace MaterialDesignThemes.Wpf;

internal interface IThemeManager
{
	event EventHandler<ThemeChangedEventArgs>? ThemeChanged;
}
