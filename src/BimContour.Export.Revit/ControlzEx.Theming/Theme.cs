using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using ControlzEx.Internal;

namespace ControlzEx.Theming;

internal class Theme
{
	public const string ThemeNameKey = "Theme.Name";

	public const string ThemeOriginKey = "Theme.Origin";

	public const string ThemeDisplayNameKey = "Theme.DisplayName";

	public const string ThemeBaseColorSchemeKey = "Theme.BaseColorScheme";

	public const string ThemeColorSchemeKey = "Theme.ColorScheme";

	public const string ThemePrimaryAccentColorKey = "Theme.PrimaryAccentColor";

	public const string ThemeShowcaseBrushKey = "Theme.ShowcaseBrush";

	public const string ThemeIsRuntimeGeneratedKey = "Theme.IsRuntimeGenerated";

	public const string ThemeIsHighContrastKey = "Theme.IsHighContrast";

	public const string ThemeInstanceKey = "Theme.ThemeInstance";

	public static readonly Dictionary<Uri, bool> ThemeDictionaryCache = new Dictionary<Uri, bool>();

	public bool IsRuntimeGenerated { get; }

	public bool IsHighContrast { get; }

	public string Name { get; }

	public string DisplayName { get; }

	public string BaseColorScheme { get; }

	public Color PrimaryAccentColor { get; set; }

	public string ColorScheme { get; }

	public Brush ShowcaseBrush { get; }

	public ResourceDictionary Resources { get; } = new ResourceDictionary();

	public ReadOnlyObservableCollection<LibraryTheme> LibraryThemes { get; }

	private ObservableCollection<LibraryTheme> LibraryThemesInternal { get; } = new ObservableCollection<LibraryTheme>();

	public Theme(LibraryTheme libraryTheme)
		: this(libraryTheme.Name, libraryTheme.DisplayName, libraryTheme.BaseColorScheme, libraryTheme.ColorScheme, libraryTheme.PrimaryAccentColor, libraryTheme.ShowcaseBrush, libraryTheme.IsRuntimeGenerated, libraryTheme.IsHighContrast)
	{
		if (libraryTheme == null)
		{
			throw new ArgumentNullException("libraryTheme");
		}
		AddLibraryTheme(libraryTheme);
	}

	public Theme(string name, string displayName, string baseColorScheme, string colorScheme, Color primaryAccentColor, Brush showcaseBrush, bool isRuntimeGenerated, bool isHighContrast)
	{
		IsRuntimeGenerated = isRuntimeGenerated;
		IsHighContrast = isHighContrast;
		Name = name;
		DisplayName = displayName;
		BaseColorScheme = baseColorScheme;
		ColorScheme = colorScheme;
		PrimaryAccentColor = primaryAccentColor;
		ShowcaseBrush = showcaseBrush;
		LibraryThemes = new ReadOnlyObservableCollection<LibraryTheme>(LibraryThemesInternal);
		Resources["Theme.ThemeInstance"] = this;
	}

	public Theme EnsureAllLibraryThemeProvidersProvided()
	{
		IEnumerable<LibraryThemeProvider> enumerable = ThemeManager.Current.LibraryThemeProviders.Except(LibraryThemes.Select((LibraryTheme x) => x.LibraryThemeProvider));
		foreach (LibraryThemeProvider item in enumerable)
		{
			LibraryTheme libraryTheme = item?.ProvideMissingLibraryTheme(this);
			if (libraryTheme != null)
			{
				AddLibraryTheme(libraryTheme);
			}
		}
		return this;
	}

	public IEnumerable<ResourceDictionary> GetAllResources()
	{
		EnsureAllLibraryThemeProvidersProvided();
		foreach (LibraryTheme libraryTheme in LibraryThemes)
		{
			foreach (ResourceDictionary mergedDictionary in libraryTheme.Resources.MergedDictionaries)
			{
				yield return mergedDictionary;
			}
		}
	}

	public Theme AddLibraryTheme(LibraryTheme libraryTheme)
	{
		if (libraryTheme == null)
		{
			throw new ArgumentNullException("libraryTheme");
		}
		if (libraryTheme.ParentTheme != null)
		{
			throw new ArgumentException("The theme already has a parent.");
		}
		if (!LibraryThemesInternal.Contains(libraryTheme))
		{
			LibraryThemesInternal.Add(libraryTheme);
			libraryTheme.ParentTheme = this;
			Resources.MergedDictionaries.Add(libraryTheme.Resources);
		}
		return this;
	}

	public override string ToString()
	{
		return $"DisplayName={DisplayName}, Name={Name}, IsHighContrast={IsHighContrast}, IsRuntimeGenerated={IsRuntimeGenerated}";
	}

	public static string? GetThemeName(ResourceDictionary resourceDictionary)
	{
		if (resourceDictionary == null)
		{
			throw new ArgumentNullException("resourceDictionary");
		}
		if (!IsThemeDictionary(resourceDictionary))
		{
			return null;
		}
		return ResourceDictionaryHelper.GetValueFromKey(resourceDictionary, "Theme.Name") as string;
	}

	public static Theme? GetThemeInstance(ResourceDictionary resourceDictionary)
	{
		if (resourceDictionary == null)
		{
			throw new ArgumentNullException("resourceDictionary");
		}
		if (!IsThemeDictionary(resourceDictionary))
		{
			return null;
		}
		return ResourceDictionaryHelper.GetValueFromKey(resourceDictionary, "Theme.ThemeInstance") as Theme;
	}

	public static bool IsThemeDictionary(ResourceDictionary resourceDictionary)
	{
		if (resourceDictionary == null)
		{
			throw new ArgumentNullException("resourceDictionary");
		}
		Uri source = resourceDictionary.Source;
		if ((object)source != null && ThemeDictionaryCache.TryGetValue(source, out var value))
		{
			return value;
		}
		bool flag = ResourceDictionaryHelper.ContainsKey(resourceDictionary, "Theme.ThemeInstance") || !string.IsNullOrEmpty(ResourceDictionaryHelper.GetValueFromKey(resourceDictionary, "Theme.Name") as string);
		if ((object)source != null)
		{
			ThemeDictionaryCache[source] = flag;
		}
		return flag;
	}

	public static bool IsRuntimeGeneratedThemeDictionary(ResourceDictionary resourceDictionary)
	{
		if (IsThemeDictionary(resourceDictionary))
		{
			if (!ResourceDictionaryHelper.ContainsKey(resourceDictionary, "Theme.ThemeInstance") || !((Theme)resourceDictionary["Theme.ThemeInstance"]).IsRuntimeGenerated)
			{
				if (ResourceDictionaryHelper.ContainsKey(resourceDictionary, "Theme.IsRuntimeGenerated"))
				{
					return (bool)resourceDictionary["Theme.IsRuntimeGenerated"];
				}
				return false;
			}
			return true;
		}
		return false;
	}
}
