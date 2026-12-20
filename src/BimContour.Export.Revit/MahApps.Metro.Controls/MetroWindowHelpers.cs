using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ControlzEx.Theming;
using ControlzEx.Windows.Shell;

namespace MahApps.Metro.Controls;

internal static class MetroWindowHelpers
{
	public static void SetIsHitTestVisibleInChromeProperty<T>(this MetroWindow window, string name, bool hitTestVisible = true) where T : class
	{
		if (window == null)
		{
			throw new ArgumentNullException("window");
		}
		IInputElement inputElement = window.GetPart<T>(name) as IInputElement;
		if (WindowChrome.GetIsHitTestVisibleInChrome(inputElement) != hitTestVisible)
		{
			WindowChrome.SetIsHitTestVisibleInChrome(inputElement, hitTestVisible);
		}
	}

	public static void SetWindowChromeResizeGripDirection(this MetroWindow window, string name, ResizeGripDirection direction)
	{
		if (window == null)
		{
			throw new ArgumentNullException("window");
		}
		IInputElement inputElement = window.GetPart(name) as IInputElement;
		if (WindowChrome.GetResizeGripDirection(inputElement) != direction)
		{
			WindowChrome.SetResizeGripDirection(inputElement, direction);
		}
	}

	public static void HandleWindowCommandsForFlyouts(this MetroWindow window, IEnumerable<Flyout> flyouts)
	{
		IEnumerable<Flyout> source = flyouts.Where((Flyout x) => x.IsOpen);
		if (!source.Any((Flyout x) => x.Position != Position.Bottom))
		{
			window.ResetAllWindowCommandsBrush();
		}
		Flyout flyout = source.Where((Flyout x) => x.Position == Position.Top).OrderByDescending(Panel.GetZIndex).FirstOrDefault();
		if (flyout != null)
		{
			window.UpdateWindowCommandsForFlyout(flyout);
			return;
		}
		Flyout flyout2 = source.Where((Flyout x) => x.Position == Position.Left).OrderByDescending(Panel.GetZIndex).FirstOrDefault();
		if (flyout2 != null)
		{
			window.UpdateWindowCommandsForFlyout(flyout2);
		}
		Flyout flyout3 = source.Where((Flyout x) => x.Position == Position.Right).OrderByDescending(Panel.GetZIndex).FirstOrDefault();
		if (flyout3 != null)
		{
			window.UpdateWindowCommandsForFlyout(flyout3);
		}
	}

	private static Theme GetCurrentTheme(MetroWindow window)
	{
		if (window == null)
		{
			throw new ArgumentNullException("window");
		}
		Theme theme = ThemeManager.Current.DetectTheme(window);
		if (theme == null && Application.Current != null)
		{
			theme = ((Application.Current.MainWindow == null) ? ThemeManager.Current.DetectTheme(Application.Current) : ThemeManager.Current.DetectTheme(Application.Current.MainWindow));
		}
		return theme;
	}

	public static void ResetAllWindowCommandsBrush(this MetroWindow window)
	{
		Theme currentTheme = GetCurrentTheme(window);
		window.ChangeAllWindowCommandsBrush(window.OverrideDefaultWindowCommandsBrush, currentTheme);
		window.ChangeAllWindowButtonCommandsBrush(window.OverrideDefaultWindowCommandsBrush, currentTheme);
	}

	public static void UpdateWindowCommandsForFlyout(this MetroWindow window, Flyout flyout)
	{
		Theme currentTheme = GetCurrentTheme(window);
		window.ChangeAllWindowCommandsBrush(window.OverrideDefaultWindowCommandsBrush, currentTheme);
		window.ChangeAllWindowButtonCommandsBrush(window.OverrideDefaultWindowCommandsBrush ?? flyout.Foreground, currentTheme, flyout.Theme, flyout.Position);
	}

	private static void ChangeAllWindowCommandsBrush(this MetroWindow window, Brush foregroundBrush, Theme currentAppTheme)
	{
		if (foregroundBrush == null)
		{
			window.LeftWindowCommands?.ClearValue(Control.ForegroundProperty);
			window.RightWindowCommands?.ClearValue(Control.ForegroundProperty);
		}
		string value = ((currentAppTheme != null && currentAppTheme.BaseColorScheme == ThemeManager.BaseColorDark) ? ThemeManager.BaseColorDark : ThemeManager.BaseColorLight);
		window.LeftWindowCommands?.SetValue(WindowCommands.ThemeProperty, value);
		window.RightWindowCommands?.SetValue(WindowCommands.ThemeProperty, value);
		if (foregroundBrush != null)
		{
			window.LeftWindowCommands?.SetValue(Control.ForegroundProperty, foregroundBrush);
			window.RightWindowCommands?.SetValue(Control.ForegroundProperty, foregroundBrush);
		}
	}

	private static void ChangeAllWindowButtonCommandsBrush(this MetroWindow window, Brush foregroundBrush, Theme currentAppTheme, FlyoutTheme flyoutTheme = FlyoutTheme.Adapt, Position position = Position.Top)
	{
		if (position == Position.Right || position == Position.Top)
		{
			if (foregroundBrush == null)
			{
				window.WindowButtonCommands?.ClearValue(Control.ForegroundProperty);
			}
			string text = ((currentAppTheme != null && currentAppTheme.BaseColorScheme == ThemeManager.BaseColorDark) ? ThemeManager.BaseColorDark : ThemeManager.BaseColorLight);
			switch (flyoutTheme)
			{
			case FlyoutTheme.Light:
				text = ThemeManager.BaseColorLight;
				break;
			case FlyoutTheme.Dark:
				text = ThemeManager.BaseColorDark;
				break;
			case FlyoutTheme.Inverse:
				text = ((text == ThemeManager.BaseColorLight) ? ThemeManager.BaseColorDark : ThemeManager.BaseColorLight);
				break;
			}
			window.WindowButtonCommands?.SetValue(WindowButtonCommands.ThemeProperty, text);
			if (foregroundBrush != null)
			{
				window.WindowButtonCommands?.SetValue(Control.ForegroundProperty, foregroundBrush);
			}
		}
	}
}
