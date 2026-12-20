#define TRACE
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Security;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;

namespace ControlzEx.Theming;

internal class ThemeManager
{
	public static readonly string BaseColorLight;

	public const string BaseColorLightConst = "Light";

	public static readonly string BaseColorDark;

	public const string BaseColorDarkConst = "Dark";

	private bool isEnsuringThemesOrRegisteringProvider;

	private readonly ObservableCollection<LibraryThemeProvider> libraryThemeProvidersInternal;

	private readonly ObservableCollection<Theme> themesInternal;

	private readonly ReadOnlyObservableCollection<Theme> themes;

	private readonly ObservableCollection<string> baseColorsInternal;

	private readonly ReadOnlyObservableCollection<string> baseColors;

	private readonly ObservableCollection<string> colorSchemesInternal;

	private readonly ReadOnlyObservableCollection<string> colorSchemes;

	private ThemeSyncMode themeSyncMode;

	private bool isSyncScheduled;

	public static ThemeManager Current { get; set; }

	public ReadOnlyObservableCollection<LibraryThemeProvider> LibraryThemeProviders { get; }

	public ReadOnlyObservableCollection<Theme> Themes
	{
		get
		{
			EnsureThemes();
			return themes;
		}
	}

	public ReadOnlyObservableCollection<string> BaseColors
	{
		get
		{
			EnsureThemes();
			return baseColors;
		}
	}

	public ReadOnlyObservableCollection<string> ColorSchemes
	{
		get
		{
			EnsureThemes();
			return colorSchemes;
		}
	}

	public ThemeSyncMode ThemeSyncMode
	{
		get
		{
			return themeSyncMode;
		}
		set
		{
			if (value != themeSyncMode)
			{
				themeSyncMode = value;
				SystemEvents.UserPreferenceChanged -= HandleUserPreferenceChanged;
				SystemParameters.StaticPropertyChanged -= HandleStaticPropertyChanged;
				if (themeSyncMode != ThemeSyncMode.DoNotSync)
				{
					SystemEvents.UserPreferenceChanged += HandleUserPreferenceChanged;
					SystemParameters.StaticPropertyChanged += HandleStaticPropertyChanged;
				}
			}
		}
	}

	public event EventHandler<ThemeChangedEventArgs>? ThemeChanged;

	static ThemeManager()
	{
		BaseColorLight = "Light";
		BaseColorDark = "Dark";
		Current = new ThemeManager();
	}

	public ThemeManager()
	{
		libraryThemeProvidersInternal = new ObservableCollection<LibraryThemeProvider>();
		LibraryThemeProviders = new ReadOnlyObservableCollection<LibraryThemeProvider>(libraryThemeProvidersInternal);
		themesInternal = new ObservableCollection<Theme>();
		themes = new ReadOnlyObservableCollection<Theme>(themesInternal);
		ICollectionView defaultView = CollectionViewSource.GetDefaultView(themes);
		defaultView.SortDescriptions.Add(new SortDescription("DisplayName", ListSortDirection.Ascending));
		themesInternal.CollectionChanged += ThemesInternalCollectionChanged;
		baseColorsInternal = new ObservableCollection<string>();
		baseColors = new ReadOnlyObservableCollection<string>(baseColorsInternal);
		ICollectionView defaultView2 = CollectionViewSource.GetDefaultView(baseColors);
		defaultView2.SortDescriptions.Add(new SortDescription(string.Empty, ListSortDirection.Ascending));
		colorSchemesInternal = new ObservableCollection<string>();
		colorSchemes = new ReadOnlyObservableCollection<string>(colorSchemesInternal);
		ICollectionView defaultView3 = CollectionViewSource.GetDefaultView(colorSchemes);
		defaultView3.SortDescriptions.Add(new SortDescription(string.Empty, ListSortDirection.Ascending));
	}

	private void EnsureThemes()
	{
		if (themes.Count > 0 || isEnsuringThemesOrRegisteringProvider)
		{
			return;
		}
		try
		{
			isEnsuringThemesOrRegisteringProvider = true;
			foreach (LibraryThemeProvider item in libraryThemeProvidersInternal)
			{
				foreach (LibraryTheme libraryTheme in item.GetLibraryThemes())
				{
					AddLibraryTheme(libraryTheme);
				}
			}
		}
		catch (Exception innerException)
		{
			throw new InvalidOperationException("This exception happens because you are maybe running that code out of the scope of a WPF application. Most likely because you are testing your configuration inside a unit test.", innerException);
		}
		finally
		{
			isEnsuringThemesOrRegisteringProvider = false;
		}
	}

	public void RegisterLibraryThemeProvider(LibraryThemeProvider libraryThemeProvider)
	{
		if (libraryThemeProvider == null)
		{
			throw new ArgumentNullException("libraryThemeProvider");
		}
		if (libraryThemeProvidersInternal.Any((LibraryThemeProvider x) => x.GetType() == libraryThemeProvider.GetType()))
		{
			return;
		}
		libraryThemeProvidersInternal.Add(libraryThemeProvider);
		try
		{
			isEnsuringThemesOrRegisteringProvider = true;
			foreach (LibraryTheme libraryTheme in libraryThemeProvider.GetLibraryThemes())
			{
				AddLibraryTheme(libraryTheme);
			}
		}
		finally
		{
			isEnsuringThemesOrRegisteringProvider = false;
		}
	}

	private void ThemesInternalCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
		{
			foreach (Theme item in e.NewItems.OfType<Theme>())
			{
				if (!baseColorsInternal.Contains(item.BaseColorScheme))
				{
					baseColorsInternal.Add(item.BaseColorScheme);
				}
				if (!colorSchemesInternal.Contains(item.ColorScheme))
				{
					colorSchemesInternal.Add(item.ColorScheme);
				}
			}
			break;
		}
		case NotifyCollectionChangedAction.Remove:
		{
			foreach (Theme oldItem in e.OldItems.OfType<Theme>())
			{
				if (!themesInternal.Any((Theme x) => x.BaseColorScheme == oldItem.BaseColorScheme))
				{
					baseColorsInternal.Remove(oldItem.BaseColorScheme);
				}
				if (!themesInternal.Any((Theme x) => x.ColorScheme == oldItem.ColorScheme))
				{
					baseColorsInternal.Remove(oldItem.ColorScheme);
				}
			}
			break;
		}
		case NotifyCollectionChangedAction.Reset:
			baseColorsInternal.Clear();
			colorSchemesInternal.Clear();
			foreach (Theme item2 in from x in themesInternal
				group x by x.BaseColorScheme into x
				select x.First())
			{
				baseColorsInternal.Add(item2.BaseColorScheme);
			}
			{
				foreach (Theme item3 in from x in themesInternal
					group x by x.ColorScheme into x
					select x.First())
				{
					colorSchemesInternal.Add(item3.ColorScheme);
				}
				break;
			}
		case NotifyCollectionChangedAction.Replace:
		case NotifyCollectionChangedAction.Move:
			break;
		}
	}

	public void ClearThemes()
	{
		themesInternal.Clear();
	}

	public Theme AddLibraryTheme(LibraryTheme libraryTheme)
	{
		Theme theme = GetTheme(libraryTheme.Name, libraryTheme.IsHighContrast);
		if (theme != null)
		{
			theme.AddLibraryTheme(libraryTheme);
			return theme;
		}
		theme = new Theme(libraryTheme);
		themesInternal.Add(theme);
		return theme;
	}

	public Theme AddTheme(Theme theme)
	{
		Theme theme2 = GetTheme(theme.Name, theme.IsHighContrast);
		if (theme2 != null)
		{
			return theme2;
		}
		themesInternal.Add(theme);
		return theme;
	}

	public Theme? GetTheme(string name, bool highContrast = false)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		return Themes.FirstOrDefault((Theme x) => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase) && x.IsHighContrast == highContrast);
	}

	public Theme? GetTheme(string baseColorScheme, string colorScheme, bool highContrast = false)
	{
		if (baseColorScheme == null)
		{
			throw new ArgumentNullException("baseColorScheme");
		}
		if (colorScheme == null)
		{
			throw new ArgumentNullException("colorScheme");
		}
		Theme theme = Themes.FirstOrDefault((Theme x) => x.BaseColorScheme == baseColorScheme && x.ColorScheme == colorScheme && x.IsHighContrast == highContrast);
		if ((theme == null) & highContrast)
		{
			theme = Themes.FirstOrDefault((Theme x) => x.BaseColorScheme == baseColorScheme && x.ColorScheme == "Generic" && x.IsHighContrast == highContrast) ?? Themes.FirstOrDefault((Theme x) => x.BaseColorScheme == baseColorScheme && x.IsHighContrast == highContrast);
		}
		return theme;
	}

	public Theme? GetTheme(ResourceDictionary resourceDictionary)
	{
		if (resourceDictionary == null)
		{
			throw new ArgumentNullException("resourceDictionary");
		}
		Theme themeInstance = Theme.GetThemeInstance(resourceDictionary);
		if (themeInstance != null)
		{
			return themeInstance;
		}
		Theme theme = Themes.FirstOrDefault((Theme x) => x.Name == Theme.GetThemeName(resourceDictionary));
		if (theme != null)
		{
			return theme;
		}
		if (IsRuntimeGeneratedThemeDictionary(resourceDictionary))
		{
			foreach (object key in resourceDictionary.Keys)
			{
				if ("Theme.ThemeInstance".Equals(key))
				{
					return (Theme)resourceDictionary[key];
				}
			}
			foreach (object key2 in resourceDictionary.Keys)
			{
				if ("Theme.LibraryThemeInstance".Equals(key2))
				{
					Theme parentTheme = ((LibraryTheme)resourceDictionary[key2]).ParentTheme;
					if (parentTheme != null)
					{
						return parentTheme;
					}
				}
			}
			return new Theme(new LibraryTheme(resourceDictionary, null));
		}
		return null;
	}

	public Theme? GetInverseTheme(Theme theme)
	{
		if (theme == null)
		{
			throw new ArgumentNullException("theme");
		}
		if (theme.IsRuntimeGenerated)
		{
			string baseColorScheme = theme.BaseColorScheme;
			if (baseColorScheme == "Dark")
			{
				return RuntimeThemeGenerator.Current.GenerateRuntimeTheme(BaseColorLight, theme.PrimaryAccentColor, theme.IsHighContrast);
			}
			if (baseColorScheme == "Light")
			{
				return RuntimeThemeGenerator.Current.GenerateRuntimeTheme(BaseColorDark, theme.PrimaryAccentColor, theme.IsHighContrast);
			}
		}
		else
		{
			string baseColorScheme2 = theme.BaseColorScheme;
			if (baseColorScheme2 == "Dark")
			{
				return GetTheme(BaseColorLight, theme.ColorScheme, theme.IsHighContrast);
			}
			if (baseColorScheme2 == "Light")
			{
				return GetTheme(BaseColorDark, theme.ColorScheme, theme.IsHighContrast);
			}
		}
		return null;
	}

	public bool IsThemeDictionary(ResourceDictionary resourceDictionary)
	{
		return Theme.IsThemeDictionary(resourceDictionary);
	}

	public bool IsRuntimeGeneratedThemeDictionary(ResourceDictionary resourceDictionary)
	{
		return Theme.IsRuntimeGeneratedThemeDictionary(resourceDictionary);
	}

	[SecurityCritical]
	public Theme ChangeTheme(Application app, string themeName, bool highContrast = false)
	{
		if (app == null)
		{
			throw new ArgumentNullException("app");
		}
		if (string.IsNullOrEmpty(themeName))
		{
			throw new ArgumentNullException("themeName");
		}
		return ChangeTheme(app, app.Resources, GetTheme(themeName, highContrast));
	}

	[SecurityCritical]
	public Theme ChangeTheme(FrameworkElement frameworkElement, string themeName, bool highContrast = false)
	{
		if (frameworkElement == null)
		{
			throw new ArgumentNullException("frameworkElement");
		}
		if (string.IsNullOrEmpty(themeName))
		{
			throw new ArgumentNullException("themeName");
		}
		return ChangeTheme(frameworkElement, GetTheme(themeName, highContrast));
	}

	[SecurityCritical]
	public Theme ChangeTheme(Application app, Theme newTheme)
	{
		if (app == null)
		{
			throw new ArgumentNullException("app");
		}
		if (newTheme == null)
		{
			throw new ArgumentNullException("newTheme");
		}
		return ChangeTheme(app, app.Resources, newTheme);
	}

	[SecurityCritical]
	public Theme ChangeTheme(FrameworkElement frameworkElement, Theme newTheme)
	{
		if (frameworkElement == null)
		{
			throw new ArgumentNullException("frameworkElement");
		}
		if (newTheme == null)
		{
			throw new ArgumentNullException("newTheme");
		}
		Theme oldTheme = DetectTheme(frameworkElement);
		return ChangeTheme(frameworkElement, frameworkElement.Resources, oldTheme, newTheme);
	}

	[SecurityCritical]
	public Theme ChangeTheme(object? target, ResourceDictionary resourceDictionary, Theme newTheme)
	{
		if (resourceDictionary == null)
		{
			throw new ArgumentNullException("resourceDictionary");
		}
		if (newTheme == null)
		{
			throw new ArgumentNullException("newTheme");
		}
		Theme oldTheme = DetectTheme(resourceDictionary);
		return ChangeTheme(target, resourceDictionary, oldTheme, newTheme);
	}

	[SecurityCritical]
	private Theme ChangeTheme(object? target, ResourceDictionary resourceDictionary, Theme? oldTheme, Theme newTheme)
	{
		if (resourceDictionary == null)
		{
			throw new ArgumentNullException("resourceDictionary");
		}
		if (newTheme == null)
		{
			throw new ArgumentNullException("newTheme");
		}
		bool flag = false;
		if (oldTheme != newTheme)
		{
			resourceDictionary.BeginInit();
			try
			{
				ResourceDictionary resourceDictionary2 = null;
				List<ResourceDictionary> list = null;
				if (oldTheme != null)
				{
					resourceDictionary2 = resourceDictionary.MergedDictionaries.FirstOrDefault((ResourceDictionary d) => Theme.GetThemeInstance(d) == oldTheme);
					if (resourceDictionary2 == null)
					{
						list = resourceDictionary.MergedDictionaries.Where((ResourceDictionary d) => Theme.GetThemeName(d) == oldTheme.Name).ToList();
					}
				}
				newTheme.EnsureAllLibraryThemeProvidersProvided();
				resourceDictionary.MergedDictionaries.Add(newTheme.Resources);
				if (resourceDictionary2 != null)
				{
					resourceDictionary.MergedDictionaries.Remove(resourceDictionary2);
				}
				else if (list != null)
				{
					foreach (ResourceDictionary item in list)
					{
						resourceDictionary.MergedDictionaries.Remove(item);
					}
				}
				flag = true;
			}
			finally
			{
				resourceDictionary.EndInit();
			}
		}
		if (flag)
		{
			OnThemeChanged(target, resourceDictionary, oldTheme, newTheme);
		}
		return newTheme;
	}

	[SecurityCritical]
	public Theme? ChangeTheme(Application app, string baseColorScheme, string colorScheme)
	{
		if (app == null)
		{
			throw new ArgumentNullException("app");
		}
		if (string.IsNullOrEmpty(baseColorScheme))
		{
			throw new ArgumentNullException("baseColorScheme");
		}
		if (string.IsNullOrEmpty(colorScheme))
		{
			throw new ArgumentNullException("colorScheme");
		}
		Theme theme = DetectTheme(app);
		if (theme == null)
		{
			return null;
		}
		return ChangeTheme(app, app.Resources, theme, baseColorScheme, colorScheme);
	}

	[SecurityCritical]
	public Theme? ChangeTheme(FrameworkElement frameworkElement, string baseColorScheme, string colorScheme)
	{
		if (frameworkElement == null)
		{
			throw new ArgumentNullException("frameworkElement");
		}
		if (string.IsNullOrEmpty(baseColorScheme))
		{
			throw new ArgumentNullException("baseColorScheme");
		}
		if (string.IsNullOrEmpty(colorScheme))
		{
			throw new ArgumentNullException("colorScheme");
		}
		Theme theme = DetectTheme(frameworkElement);
		if (theme == null)
		{
			return null;
		}
		return ChangeTheme(frameworkElement, frameworkElement.Resources, theme, baseColorScheme, colorScheme);
	}

	[SecurityCritical]
	public Theme? ChangeTheme(object? target, ResourceDictionary resourceDictionary, Theme oldTheme, string baseColorScheme, string colorScheme)
	{
		if (resourceDictionary == null)
		{
			throw new ArgumentNullException("resourceDictionary");
		}
		if (string.IsNullOrEmpty(baseColorScheme))
		{
			throw new ArgumentNullException("baseColorScheme");
		}
		if (string.IsNullOrEmpty(colorScheme))
		{
			throw new ArgumentNullException("colorScheme");
		}
		Theme theme = GetTheme(baseColorScheme, colorScheme, oldTheme.IsHighContrast);
		if (theme == null)
		{
			Trace.TraceError($"Could not find a theme with base color scheme '{baseColorScheme}', color scheme '{colorScheme}' and high contrast equals {oldTheme.IsHighContrast}.");
			return null;
		}
		return ChangeTheme(target, resourceDictionary, oldTheme, theme);
	}

	[SecurityCritical]
	public Theme? ChangeThemeBaseColor(Application app, string baseColorScheme)
	{
		if (app == null)
		{
			throw new ArgumentNullException("app");
		}
		if (string.IsNullOrEmpty(baseColorScheme))
		{
			throw new ArgumentNullException("baseColorScheme");
		}
		Theme theme = DetectTheme(app);
		if (theme == null)
		{
			return null;
		}
		return ChangeThemeBaseColor(app, app.Resources, theme, baseColorScheme);
	}

	[SecurityCritical]
	public Theme? ChangeThemeBaseColor(FrameworkElement frameworkElement, string baseColorScheme)
	{
		if (frameworkElement == null)
		{
			throw new ArgumentNullException("frameworkElement");
		}
		if (string.IsNullOrEmpty(baseColorScheme))
		{
			throw new ArgumentNullException("baseColorScheme");
		}
		Theme theme = DetectTheme(frameworkElement);
		if (theme == null)
		{
			return null;
		}
		return ChangeThemeBaseColor(frameworkElement, frameworkElement.Resources, theme, baseColorScheme);
	}

	[SecurityCritical]
	public Theme? ChangeThemeBaseColor(object? target, ResourceDictionary resourceDictionary, Theme? oldTheme, string baseColorScheme)
	{
		if (resourceDictionary == null)
		{
			throw new ArgumentNullException("resourceDictionary");
		}
		if (string.IsNullOrEmpty(baseColorScheme))
		{
			throw new ArgumentNullException("baseColorScheme");
		}
		Theme theme = oldTheme ?? DetectTheme(resourceDictionary);
		if (theme == null)
		{
			return null;
		}
		Theme theme2 = ChangeTheme(target, resourceDictionary, theme, baseColorScheme, theme.ColorScheme);
		if (theme2 == null && theme.IsRuntimeGenerated)
		{
			Theme theme3 = RuntimeThemeGenerator.Current.GenerateRuntimeTheme(baseColorScheme, theme.PrimaryAccentColor, theme.IsHighContrast);
			if (theme3 != null)
			{
				theme2 = ChangeTheme(target, resourceDictionary, theme, theme3);
			}
		}
		return theme2;
	}

	[SecurityCritical]
	public Theme? ChangeThemeColorScheme(Application app, string colorScheme)
	{
		if (app == null)
		{
			throw new ArgumentNullException("app");
		}
		if (string.IsNullOrEmpty(colorScheme))
		{
			throw new ArgumentNullException("colorScheme");
		}
		Theme theme = DetectTheme(app);
		if (theme == null)
		{
			return null;
		}
		return ChangeThemeColorScheme(app, app.Resources, theme, colorScheme);
	}

	[SecurityCritical]
	public Theme? ChangeThemeColorScheme(FrameworkElement frameworkElement, string colorScheme)
	{
		if (frameworkElement == null)
		{
			throw new ArgumentNullException("frameworkElement");
		}
		if (string.IsNullOrEmpty(colorScheme))
		{
			throw new ArgumentNullException("colorScheme");
		}
		Theme theme = DetectTheme(frameworkElement);
		if (theme == null)
		{
			return null;
		}
		return ChangeThemeColorScheme(frameworkElement, frameworkElement.Resources, theme, colorScheme);
	}

	[SecurityCritical]
	public Theme? ChangeThemeColorScheme(object? target, ResourceDictionary resourceDictionary, Theme? oldTheme, string colorScheme)
	{
		if (resourceDictionary == null)
		{
			throw new ArgumentNullException("resourceDictionary");
		}
		if (string.IsNullOrEmpty(colorScheme))
		{
			throw new ArgumentNullException("colorScheme");
		}
		Theme theme = oldTheme ?? DetectTheme(resourceDictionary);
		if (theme == null)
		{
			return null;
		}
		Theme theme2 = ChangeTheme(target, resourceDictionary, theme, theme.BaseColorScheme, colorScheme);
		if (theme2 == null && theme.IsRuntimeGenerated && TryConvertColorFromString(colorScheme, out var color))
		{
			Theme theme3 = RuntimeThemeGenerator.Current.GenerateRuntimeTheme(theme.BaseColorScheme, color, theme.IsHighContrast);
			if (theme3 != null)
			{
				theme2 = ChangeTheme(target, resourceDictionary, theme, theme3);
			}
		}
		return theme2;
	}

	[SecurityCritical]
	public void ApplyThemeResourcesFromTheme(ResourceDictionary resourceDictionary, Theme newTheme)
	{
		if (resourceDictionary == null)
		{
			throw new ArgumentNullException("resourceDictionary");
		}
		if (newTheme == null)
		{
			throw new ArgumentNullException("newTheme");
		}
		newTheme.EnsureAllLibraryThemeProvidersProvided();
		ApplyResourceDictionary(resourceDictionary, newTheme.Resources);
	}

	[SecurityCritical]
	private void ApplyResourceDictionary(ResourceDictionary oldRd, ResourceDictionary newRd)
	{
		if (oldRd == null)
		{
			throw new ArgumentNullException("oldRd");
		}
		if (newRd == null)
		{
			throw new ArgumentNullException("newRd");
		}
		oldRd.BeginInit();
		ApplyResourceDictionaryEntries(oldRd, newRd);
		oldRd.EndInit();
	}

	private void ApplyResourceDictionaryEntries(ResourceDictionary oldRd, ResourceDictionary newRd)
	{
		foreach (ResourceDictionary mergedDictionary in newRd.MergedDictionaries)
		{
			ApplyResourceDictionaryEntries(oldRd, mergedDictionary);
		}
		foreach (DictionaryEntry item in newRd)
		{
			if (oldRd.Contains(item.Key))
			{
				oldRd.Remove(item.Key);
			}
			oldRd.Add(item.Key, item.Value);
		}
	}

	public Theme? DetectTheme()
	{
		if (Application.Current == null)
		{
			return null;
		}
		Theme theme = DetectTheme(Application.Current);
		if (theme == null && Application.Current.MainWindow != null)
		{
			try
			{
				theme = DetectTheme(Application.Current.MainWindow);
				if (theme != null)
				{
					return theme;
				}
			}
			catch (Exception arg)
			{
				Trace.TraceWarning($"Failed to detect app style on main window.{Environment.NewLine}{arg}");
			}
		}
		return theme;
	}

	public Theme? DetectTheme(Application app)
	{
		if (app == null)
		{
			throw new ArgumentNullException("app");
		}
		return DetectTheme(app.Resources);
	}

	public Theme? DetectTheme(FrameworkElement frameworkElement)
	{
		if (frameworkElement == null)
		{
			throw new ArgumentNullException("frameworkElement");
		}
		return DetectTheme(frameworkElement.Resources) ?? ((Application.Current != null) ? DetectTheme(Application.Current.Resources) : null);
	}

	public Theme? DetectTheme(ResourceDictionary resourceDictionary)
	{
		if (resourceDictionary == null)
		{
			throw new ArgumentNullException("resourceDictionary");
		}
		if (DetectThemeFromResources(resourceDictionary, out Theme detectedTheme))
		{
			return detectedTheme;
		}
		return null;
	}

	private bool DetectThemeFromResources(ResourceDictionary dict, out Theme? detectedTheme)
	{
		foreach (ResourceDictionary item in dict.MergedDictionaries.Reverse())
		{
			if (item != null)
			{
				Theme theme;
				if ((theme = GetTheme(item)) != null)
				{
					detectedTheme = theme;
					return true;
				}
				if (DetectThemeFromResources(item, out detectedTheme))
				{
					return true;
				}
			}
		}
		detectedTheme = null;
		return false;
	}

	[SecurityCritical]
	private void OnThemeChanged(object? target, ResourceDictionary targetResourceDictionary, Theme? oldTheme, Theme newTheme)
	{
		ThemeChanged?.Invoke(Application.Current, new ThemeChangedEventArgs(target, targetResourceDictionary, oldTheme, newTheme));
	}

	public void SyncTheme()
	{
		SyncTheme(ThemeSyncMode);
	}

	public void SyncTheme(ThemeSyncMode? syncMode)
	{
		try
		{
			ThemeSyncMode themeSyncMode = syncMode ?? this.themeSyncMode;
			if (themeSyncMode != ThemeSyncMode.DoNotSync && Application.Current != null)
			{
				Theme theme = DetectTheme();
				string text = null;
				if (themeSyncMode.HasFlag(ThemeSyncMode.SyncWithAppMode))
				{
					text = WindowsThemeHelper.GetWindowsBaseColor();
				}
				else if (text == null)
				{
					text = theme?.BaseColorScheme ?? BaseColorLight;
				}
				string text2 = null;
				if (themeSyncMode.HasFlag(ThemeSyncMode.SyncWithAccent))
				{
					text2 = WindowsThemeHelper.GetWindowsAccentColor().ToString();
				}
				else if (text2 == null)
				{
					text2 = theme?.ColorScheme ?? WindowsThemeHelper.GetWindowsAccentColor().ToString();
				}
				bool flag = themeSyncMode.HasFlag(ThemeSyncMode.SyncWithHighContrast) && WindowsThemeHelper.IsHighContrastEnabled();
				Theme theme2 = GetTheme(text, text2, flag) ?? RuntimeThemeGenerator.Current.GenerateRuntimeThemeFromWindowsSettings(text, flag, libraryThemeProvidersInternal);
				if (theme2 != null && theme2 != theme)
				{
					ChangeTheme(Application.Current, theme2);
				}
			}
		}
		finally
		{
			isSyncScheduled = false;
		}
	}

	private void HandleUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
	{
		if (e.Category == UserPreferenceCategory.General && !isSyncScheduled)
		{
			isSyncScheduled = true;
			Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, (Action)(() =>
			{
				SyncTheme(ThemeSyncMode);
			}));
		}
	}

	private void HandleStaticPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "HighContrast" && !isSyncScheduled)
		{
			isSyncScheduled = true;
			Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, (Action)(() =>
			{
				SyncTheme(ThemeSyncMode);
			}));
		}
	}

	private static bool TryConvertColorFromString(string colorScheme, out Color color)
	{
		try
		{
			object obj = ColorConverter.ConvertFromString(colorScheme);
			if (obj == null)
			{
				color = default;
				return false;
			}
			color = (Color)obj;
			return true;
		}
		catch (Exception ex)
		{
			Trace.TraceWarning(ex.ToString());
			color = default;
			return false;
		}
	}
}
