using System;
using System.Windows;
using System.Windows.Media;
using ControlzEx.Internal;

namespace ControlzEx.Theming;

internal class LibraryTheme
{
	public const string LibraryThemeInstanceKey = "Theme.LibraryThemeInstance";

	public const string LibraryThemeAlternativeColorSchemeKey = "Theme.AlternativeColorScheme";

	public const string RuntimeThemeColorValuesKey = "Theme.RuntimeThemeColorValues";

	public bool IsRuntimeGenerated { get; }

	public bool IsHighContrast { get; }

	public string Name { get; }

	public string? Origin { get; }

	public string DisplayName { get; }

	public string BaseColorScheme { get; }

	public string ColorScheme { get; }

	public Color PrimaryAccentColor { get; set; }

	public Brush ShowcaseBrush { get; }

	public ResourceDictionary Resources { get; } = new ResourceDictionary();

	public string AlternativeColorScheme { get; set; }

	public Theme? ParentTheme { get; internal set; }

	public LibraryThemeProvider? LibraryThemeProvider { get; }

	public LibraryTheme(Uri resourceAddress, LibraryThemeProvider? libraryThemeProvider)
		: this(CreateResourceDictionary(resourceAddress), libraryThemeProvider)
	{
	}

	public LibraryTheme(ResourceDictionary resourceDictionary, LibraryThemeProvider? libraryThemeProvider)
	{
		if (resourceDictionary == null)
		{
			throw new ArgumentNullException("resourceDictionary");
		}
		LibraryThemeProvider = libraryThemeProvider;
		IsRuntimeGenerated = (bool)(resourceDictionary["Theme.IsRuntimeGenerated"] ?? ((object)false));
		IsHighContrast = (bool)(resourceDictionary["Theme.IsHighContrast"] ?? ((object)false));
		Name = (string)resourceDictionary["Theme.Name"];
		Origin = (string)resourceDictionary["Theme.Origin"];
		DisplayName = (string)resourceDictionary["Theme.DisplayName"];
		BaseColorScheme = (string)resourceDictionary["Theme.BaseColorScheme"];
		ColorScheme = (string)resourceDictionary["Theme.ColorScheme"];
		AlternativeColorScheme = (string)resourceDictionary["Theme.AlternativeColorScheme"];
		PrimaryAccentColor = (resourceDictionary["Theme.PrimaryAccentColor"] as Color?) ?? throw new ArgumentException("Resource key \"Theme.PrimaryAccentColor\" is missing, is null or is not a color.");
		ShowcaseBrush = ((Brush)resourceDictionary["Theme.ShowcaseBrush"]) ?? new SolidColorBrush(PrimaryAccentColor);
		AddResource(resourceDictionary);
		Resources["Theme.LibraryThemeInstance"] = this;
	}

	public virtual bool Matches(LibraryTheme libraryTheme)
	{
		if (BaseColorScheme == libraryTheme.BaseColorScheme && ColorScheme == libraryTheme.ColorScheme)
		{
			return IsHighContrast == libraryTheme.IsHighContrast;
		}
		return false;
	}

	public virtual bool MatchesSecondTry(LibraryTheme libraryTheme)
	{
		if (BaseColorScheme == libraryTheme.BaseColorScheme && AlternativeColorScheme == libraryTheme.ColorScheme)
		{
			return IsHighContrast == libraryTheme.IsHighContrast;
		}
		return false;
	}

	public virtual bool MatchesThirdTry(LibraryTheme libraryTheme)
	{
		if (BaseColorScheme == libraryTheme.BaseColorScheme && ShowcaseBrush.ToString() == libraryTheme.ShowcaseBrush.ToString())
		{
			return IsHighContrast == libraryTheme.IsHighContrast;
		}
		return false;
	}

	public LibraryTheme AddResource(ResourceDictionary resourceDictionary)
	{
		if (resourceDictionary == null)
		{
			throw new ArgumentNullException("resourceDictionary");
		}
		Resources.MergedDictionaries.Add(resourceDictionary);
		return this;
	}

	public override string ToString()
	{
		return $"DisplayName={DisplayName}, Name={Name}, Origin={Origin}, IsHighContrast={IsHighContrast}";
	}

	public static string? GetThemeName(ResourceDictionary resourceDictionary)
	{
		return Theme.GetThemeName(resourceDictionary);
	}

	public static bool IsThemeDictionary(ResourceDictionary resourceDictionary)
	{
		if (!Theme.IsThemeDictionary(resourceDictionary))
		{
			return ResourceDictionaryHelper.ContainsKey(resourceDictionary, "Theme.LibraryThemeInstance");
		}
		return true;
	}

	public static bool IsRuntimeGeneratedThemeDictionary(ResourceDictionary resourceDictionary)
	{
		if (!Theme.IsRuntimeGeneratedThemeDictionary(resourceDictionary))
		{
			if (ResourceDictionaryHelper.ContainsKey(resourceDictionary, "Theme.LibraryThemeInstance"))
			{
				return ((LibraryTheme)resourceDictionary["Theme.LibraryThemeInstance"]).IsRuntimeGenerated;
			}
			return false;
		}
		return true;
	}

	private static ResourceDictionary CreateResourceDictionary(Uri resourceAddress)
	{
		if (resourceAddress == null)
		{
			throw new ArgumentNullException("resourceAddress");
		}
		return new ResourceDictionary
		{
			Source = resourceAddress
		};
	}
}
