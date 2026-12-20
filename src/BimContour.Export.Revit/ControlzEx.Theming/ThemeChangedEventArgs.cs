using System;
using System.Windows;

namespace ControlzEx.Theming;

internal class ThemeChangedEventArgs : EventArgs
{
	public object? Target { get; }

	public ResourceDictionary TargetResourceDictionary { get; }

	public Theme? OldTheme { get; set; }

	public Theme NewTheme { get; set; }

	public ThemeChangedEventArgs(object? target, ResourceDictionary targetResourceDictionary, Theme? oldTheme, Theme newTheme)
	{
		Target = target;
		TargetResourceDictionary = targetResourceDictionary;
		OldTheme = oldTheme;
		NewTheme = newTheme;
	}
}
