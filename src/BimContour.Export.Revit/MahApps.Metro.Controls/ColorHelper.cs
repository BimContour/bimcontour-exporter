#define TRACE
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Resources;
using System.Windows.Media;
using MahApps.Metro.Lang;

namespace MahApps.Metro.Controls;

internal static class ColorHelper
{
	public static Dictionary<Color?, string> ColorNamesDictionary { get; set; }

	static ColorHelper()
	{
		ColorNamesDictionary = new Dictionary<Color?, string>();
		ResourceManager resourceManager = new ResourceManager(typeof(ColorNames));
		ResourceSet resourceSet = resourceManager.GetResourceSet(CultureInfo.CurrentUICulture, createIfNotExists: true, tryParents: true);
		if (resourceSet == null)
		{
			return;
		}
		foreach (DictionaryEntry item in resourceSet.OfType<DictionaryEntry>())
		{
			try
			{
				if (ColorConverter.ConvertFromString(item.Key.ToString()) is Color value)
				{
					ColorNamesDictionary.Add(value, item.Value.ToString());
				}
			}
			catch (Exception)
			{
				Trace.TraceError($"{item.Key} is not a valid color key!");
			}
		}
	}

	public static Color? ColorFromString(string colorName, Dictionary<Color?, string> colorNamesDictionary)
	{
		Color? color = null;
		try
		{
			if (string.IsNullOrWhiteSpace(colorName))
			{
				return null;
			}
			if (colorNamesDictionary == null)
			{
				colorNamesDictionary = ColorNamesDictionary;
			}
			if (!colorName.StartsWith("#"))
			{
				color = colorNamesDictionary?.FirstOrDefault((KeyValuePair<Color?, string> x) => string.Equals(x.Value, colorName, StringComparison.OrdinalIgnoreCase)).Key;
			}
			Color? color2 = color;
			if (!color2.HasValue)
			{
				color = ColorConverter.ConvertFromString(colorName) as Color?;
			}
		}
		catch (FormatException)
		{
			if (colorName != null && !color.HasValue && !colorName.StartsWith("#"))
			{
				color = ColorFromString("#" + colorName);
			}
		}
		return color;
	}

	public static Color? ColorFromString(string colorName)
	{
		return ColorFromString(colorName, null);
	}

	public static string GetColorName(Color? color, Dictionary<Color?, string> colorNamesDictionary)
	{
		if (!color.HasValue)
		{
			return null;
		}
		if (colorNamesDictionary == null)
		{
			colorNamesDictionary = ColorNamesDictionary;
		}
		if (!colorNamesDictionary.TryGetValue(color, out var value))
		{
			return $"{color}";
		}
		return $"{value} ({color})";
	}

	public static string GetColorName(Color? color)
	{
		return GetColorName(color, null);
	}
}
