using System;
using System.Windows;

namespace MaterialDesignThemes.Wpf;

internal class ThemeChangedEventArgs : EventArgs
{
	public ResourceDictionary ResourceDictionary { get; }

	public Theme NewTheme { get; }

	public Theme OldTheme { get; }

	public ThemeChangedEventArgs(ResourceDictionary resourceDictionary, Theme oldTheme, Theme newTheme)
	{
		ResourceDictionary = resourceDictionary;
		OldTheme = oldTheme;
		NewTheme = newTheme;
	}
}
