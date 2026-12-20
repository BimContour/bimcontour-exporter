#define TRACE
using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows;
using System.Windows.Media;
using Microsoft.Win32;

namespace ControlzEx.Theming;

internal static class WindowsThemeHelper
{
	public static bool IsHighContrastEnabled()
	{
		return SystemParameters.HighContrast;
	}

	public static bool AppsUseLightTheme()
	{
		try
		{
			object value = Registry.GetValue("HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize", "AppsUseLightTheme", null);
			if (value == null)
			{
				return true;
			}
			return Convert.ToBoolean(value);
		}
		catch (Exception ex)
		{
			Trace.TraceError(ex.ToString());
		}
		return true;
	}

	public static bool ShowAccentColorOnTitleBarsAndWindowBorders()
	{
		try
		{
			object value = Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\Microsoft\\Windows\\DWM", "ColorPrevalence", null);
			if (value == null)
			{
				return true;
			}
			return Convert.ToBoolean(value);
		}
		catch (Exception ex)
		{
			Trace.TraceError(ex.ToString());
		}
		return true;
	}

	public static string GetWindowsBaseColor()
	{
		if (IsHighContrastEnabled())
		{
			System.Windows.Media.Color color = System.Windows.SystemColors.WindowBrush.Color;
			float brightness = System.Drawing.Color.FromArgb(color.R, color.G, color.B).GetBrightness();
			return ((double)brightness < 0.5) ? ThemeManager.BaseColorDark : ThemeManager.BaseColorLight;
		}
		return AppsUseLightTheme() ? ThemeManager.BaseColorLight : ThemeManager.BaseColorDark;
	}

	public static System.Windows.Media.Color? GetWindowsAccentColor()
	{
		System.Windows.Media.Color? result = null;
		try
		{
			object value = Registry.GetValue("HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\DWM", "ColorizationColor", null);
			if (value == null)
			{
				return null;
			}
			uint num = (uint)(int)value;
			if (num != 0)
			{
				byte[] bytes = BitConverter.GetBytes(num);
				result = System.Windows.Media.Color.FromArgb(bytes[3], bytes[2], bytes[1], bytes[0]);
			}
			return result;
		}
		catch (Exception ex)
		{
			Trace.TraceError(ex.ToString());
			return result;
		}
	}
}
