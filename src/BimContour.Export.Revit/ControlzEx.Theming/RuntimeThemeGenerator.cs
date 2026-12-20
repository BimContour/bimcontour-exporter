using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;

namespace ControlzEx.Theming;

internal class RuntimeThemeGenerator
{
	public static RuntimeThemeGenerator Current { get; set; }

	public RuntimeThemeGeneratorOptions Options { get; } = new RuntimeThemeGeneratorOptions();

	static RuntimeThemeGenerator()
	{
		Current = new RuntimeThemeGenerator();
	}

	public Theme? GenerateRuntimeThemeFromWindowsSettings(string baseColor, bool isHighContrast, params LibraryThemeProvider[] libraryThemeProviders)
	{
		return GenerateRuntimeThemeFromWindowsSettings(baseColor, isHighContrast, libraryThemeProviders.ToList());
	}

	public virtual Theme? GenerateRuntimeThemeFromWindowsSettings(string baseColor, bool isHighContrast, IEnumerable<LibraryThemeProvider> libraryThemeProviders)
	{
		Color? windowsAccentColor = WindowsThemeHelper.GetWindowsAccentColor();
		if (!windowsAccentColor.HasValue)
		{
			return null;
		}
		Color value = windowsAccentColor.Value;
		return GenerateRuntimeTheme(baseColor, value, isHighContrast, libraryThemeProviders);
	}

	public Theme? GenerateRuntimeTheme(string baseColor, Color accentColor)
	{
		return GenerateRuntimeTheme(baseColor, accentColor, isHighContrast: false, ThemeManager.Current.LibraryThemeProviders.ToList());
	}

	public virtual Theme? GenerateRuntimeTheme(string baseColor, Color accentColor, bool isHighContrast)
	{
		return GenerateRuntimeTheme(baseColor, accentColor, isHighContrast, ThemeManager.Current.LibraryThemeProviders.ToList());
	}

	public Theme? GenerateRuntimeTheme(string baseColor, Color accentColor, bool isHighContrast, params LibraryThemeProvider[] libraryThemeProviders)
	{
		return GenerateRuntimeTheme(baseColor, accentColor, isHighContrast, libraryThemeProviders.ToList());
	}

	public virtual Theme? GenerateRuntimeTheme(string baseColor, Color accentColor, bool isHighContrast, IEnumerable<LibraryThemeProvider> libraryThemeProviders)
	{
		Theme theme = null;
		foreach (LibraryThemeProvider libraryThemeProvider in libraryThemeProviders)
		{
			LibraryTheme libraryTheme = GenerateRuntimeLibraryTheme(baseColor, accentColor, isHighContrast, libraryThemeProvider);
			if (libraryTheme != null)
			{
				if (theme == null)
				{
					theme = new Theme(libraryTheme);
				}
				else
				{
					theme.AddLibraryTheme(libraryTheme);
				}
			}
		}
		return theme;
	}

	public virtual LibraryTheme? GenerateRuntimeLibraryTheme(string baseColor, Color accentColor, bool isHighContrast, LibraryThemeProvider libraryThemeProvider)
	{
		string themeGeneratorParametersContent = libraryThemeProvider.GetThemeGeneratorParametersContent();
		if (string.IsNullOrEmpty(themeGeneratorParametersContent))
		{
			return null;
		}
		string themeTemplateContent = libraryThemeProvider.GetThemeTemplateContent();
		if (string.IsNullOrEmpty(themeTemplateContent))
		{
			return null;
		}
		ThemeGenerator.ThemeGeneratorParameters parametersFromString = ThemeGenerator.Current.GetParametersFromString(themeGeneratorParametersContent);
		ThemeGenerator.ThemeGeneratorBaseColorScheme baseColorScheme = parametersFromString.BaseColorSchemes.First((ThemeGenerator.ThemeGeneratorBaseColorScheme x) => x.Name == baseColor);
		ThemeGenerator.ThemeGeneratorColorScheme themeGeneratorColorScheme = new ThemeGenerator.ThemeGeneratorColorScheme
		{
			Name = accentColor.ToString()
		};
		string themeName = baseColor + ".Runtime_" + themeGeneratorColorScheme.Name;
		string text = "Runtime " + themeGeneratorColorScheme.Name + " (" + baseColor + ")";
		if (isHighContrast)
		{
			text += " HighContrast";
		}
		Dictionary<string, string> values = themeGeneratorColorScheme.Values;
		RuntimeThemeColorValues colors = GetColors(accentColor, Options.CreateRuntimeThemeOptions(isHighContrast, parametersFromString, baseColorScheme));
		return GenerateRuntimeLibraryTheme(libraryThemeProvider, values, colors, themeTemplateContent, themeName, text, baseColorScheme, themeGeneratorColorScheme, parametersFromString);
	}

	public virtual LibraryTheme GenerateRuntimeLibraryTheme(LibraryThemeProvider libraryThemeProvider, Dictionary<string, string> values, RuntimeThemeColorValues runtimeThemeColorValues, string themeTemplateContent, string themeName, string themeDisplayName, ThemeGenerator.ThemeGeneratorBaseColorScheme baseColorScheme, ThemeGenerator.ThemeGeneratorColorScheme colorScheme, ThemeGenerator.ThemeGeneratorParameters generatorParameters)
	{
		values.Add("ThemeGenerator.Colors.PrimaryAccentColor", runtimeThemeColorValues.PrimaryAccentColor.ToString());
		values.Add("ThemeGenerator.Colors.AccentBaseColor", runtimeThemeColorValues.AccentBaseColor.ToString());
		values.Add("ThemeGenerator.Colors.AccentColor80", runtimeThemeColorValues.AccentColor80.ToString());
		values.Add("ThemeGenerator.Colors.AccentColor60", runtimeThemeColorValues.AccentColor60.ToString());
		values.Add("ThemeGenerator.Colors.AccentColor40", runtimeThemeColorValues.AccentColor40.ToString());
		values.Add("ThemeGenerator.Colors.AccentColor20", runtimeThemeColorValues.AccentColor20.ToString());
		values.Add("ThemeGenerator.Colors.HighlightColor", runtimeThemeColorValues.HighlightColor.ToString());
		values.Add("ThemeGenerator.Colors.IdealForegroundColor", runtimeThemeColorValues.IdealForegroundColor.ToString());
		libraryThemeProvider.FillColorSchemeValues(values, runtimeThemeColorValues);
		string xamlContent = ThemeGenerator.Current.GenerateColorSchemeFileContent(themeTemplateContent, themeName, themeDisplayName, baseColorScheme.Name, colorScheme.Name, colorScheme.Name, runtimeThemeColorValues.Options.IsHighContrast, colorScheme.Values, baseColorScheme.Values, generatorParameters.DefaultValues);
		string xamlText = libraryThemeProvider.PrepareXamlContent(this, xamlContent, runtimeThemeColorValues);
		ResourceDictionary resourceDictionary = (ResourceDictionary)XamlReader.Parse(xamlText);
		resourceDictionary.Add("Theme.IsRuntimeGenerated", true);
		resourceDictionary["Theme.IsHighContrast"] = runtimeThemeColorValues.Options.IsHighContrast;
		resourceDictionary["Theme.RuntimeThemeColorValues"] = runtimeThemeColorValues;
		libraryThemeProvider.PrepareRuntimeThemeResourceDictionary(this, resourceDictionary, runtimeThemeColorValues);
		return libraryThemeProvider.CreateRuntimeLibraryTheme(resourceDictionary, runtimeThemeColorValues);
	}

	public virtual RuntimeThemeColorValues GetColors(Color accentColor, RuntimeThemeOptions options)
	{
		if (options.UseHSL)
		{
			Color color = Color.FromRgb(accentColor.R, accentColor.G, accentColor.B);
			return new RuntimeThemeColorValues(options)
			{
				AccentColor = accentColor,
				AccentBaseColor = accentColor,
				PrimaryAccentColor = accentColor,
				AccentColor80 = HSLColor.GetTintedColor(color, 0.2),
				AccentColor60 = HSLColor.GetTintedColor(color, 0.4),
				AccentColor40 = HSLColor.GetTintedColor(color, 0.6),
				AccentColor20 = HSLColor.GetTintedColor(color, 0.8),
				HighlightColor = GetHighlightColor(color),
				IdealForegroundColor = GetIdealTextColor(color)
			};
		}
		return new RuntimeThemeColorValues(options)
		{
			AccentColor = accentColor,
			AccentBaseColor = accentColor,
			PrimaryAccentColor = accentColor,
			AccentColor80 = Color.FromArgb(204, accentColor.R, accentColor.G, accentColor.B),
			AccentColor60 = Color.FromArgb(153, accentColor.R, accentColor.G, accentColor.B),
			AccentColor40 = Color.FromArgb(102, accentColor.R, accentColor.G, accentColor.B),
			AccentColor20 = Color.FromArgb(51, accentColor.R, accentColor.G, accentColor.B),
			HighlightColor = GetHighlightColor(accentColor),
			IdealForegroundColor = GetIdealTextColor(accentColor)
		};
	}

	public static Color GetIdealTextColor(Color color)
	{
		int num = Convert.ToInt32((double)(int)color.R * 0.299 + (double)(int)color.G * 0.587 + (double)(int)color.B * 0.114);
		return (255 - num < 105) ? Colors.Black : Colors.White;
	}

	public static Color GetHighlightColor(Color color, int highlightFactor = 7)
	{
		return Color.FromRgb((byte)((color.R + highlightFactor > 255) ? 255u : ((uint)(color.R + highlightFactor))), (byte)((color.G + highlightFactor > 255) ? 255u : ((uint)(color.G + highlightFactor))), (byte)((color.B + highlightFactor > 255) ? 255u : ((uint)(color.B + highlightFactor))));
	}
}
