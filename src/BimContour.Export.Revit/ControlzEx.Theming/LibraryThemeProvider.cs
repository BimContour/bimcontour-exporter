using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Windows;

namespace ControlzEx.Theming;

internal abstract class LibraryThemeProvider : DependencyObject
{
	private readonly Assembly assembly;

	private readonly string assemblyName;

	private readonly string[] resourceNames;

	public string GeneratorParametersResourceName { get; protected set; } = "GeneratorParameters.json";

	public string ThemeTemplateResourceName { get; protected set; } = "Theme.Template.xaml";

	protected LibraryThemeProvider(bool registerAtThemeManager)
	{
		assembly = GetType().Assembly;
		assemblyName = assembly.GetName().Name;
		resourceNames = assembly.GetManifestResourceNames();
		if (registerAtThemeManager)
		{
			ThemeManager.Current.RegisterLibraryThemeProvider(this);
		}
	}

	public abstract void FillColorSchemeValues(Dictionary<string, string> values, RuntimeThemeColorValues colorValues);

	public virtual string? GetThemeGeneratorParametersContent()
	{
		string[] array = resourceNames;
		foreach (string text in array)
		{
			if (!ResourceNamesMatch(text, GeneratorParametersResourceName))
			{
				continue;
			}
			using Stream stream = assembly.GetManifestResourceStream(text);
			if (stream == null)
			{
				continue;
			}
			using StreamReader streamReader = new StreamReader(stream);
			return streamReader.ReadToEnd();
		}
		return null;
	}

	public virtual string? GetThemeTemplateContent()
	{
		string[] array = resourceNames;
		foreach (string text in array)
		{
			if (!ResourceNamesMatch(text, ThemeTemplateResourceName))
			{
				continue;
			}
			using Stream stream = assembly.GetManifestResourceStream(text);
			if (stream == null)
			{
				continue;
			}
			using StreamReader streamReader = new StreamReader(stream);
			return streamReader.ReadToEnd();
		}
		return null;
	}

	public virtual LibraryTheme? GetLibraryTheme(DictionaryEntry dictionaryEntry)
	{
		if (!IsPotentialThemeResourceDictionary(dictionaryEntry))
		{
			return null;
		}
		string text = dictionaryEntry.Key as string;
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		ResourceDictionary resourceDictionary = new ResourceDictionary
		{
			Source = new Uri("pack://application:,,,/" + assemblyName + ";component/" + text.Replace(".baml", ".xaml"))
		};
		if (resourceDictionary.MergedDictionaries.Count == 0 && ThemeManager.Current.IsThemeDictionary(resourceDictionary))
		{
			return new LibraryTheme(resourceDictionary, this);
		}
		return null;
	}

	public virtual IEnumerable<LibraryTheme> GetLibraryThemes()
	{
		string[] array = resourceNames;
		foreach (string text in array)
		{
			if (!text.EndsWith(".g.resources", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			ManifestResourceInfo manifestResourceInfo = assembly.GetManifestResourceInfo(text);
			if (manifestResourceInfo == null || manifestResourceInfo.ResourceLocation == ResourceLocation.ContainedInAnotherAssembly)
			{
				continue;
			}
			Stream manifestResourceStream = assembly.GetManifestResourceStream(text);
			if (manifestResourceStream == null)
			{
				continue;
			}
			using ResourceReader reader = new ResourceReader(manifestResourceStream);
			foreach (DictionaryEntry item in reader.OfType<DictionaryEntry>())
			{
				LibraryTheme libraryTheme = GetLibraryTheme(item);
				if (libraryTheme != null)
				{
					yield return libraryTheme;
				}
			}
		}
	}

	public virtual LibraryTheme? ProvideMissingLibraryTheme(Theme themeToProvideNewLibraryThemeFor)
	{
		List<LibraryTheme> list = GetLibraryThemes().ToList();
		foreach (LibraryTheme libraryTheme in themeToProvideNewLibraryThemeFor.LibraryThemes)
		{
			foreach (LibraryTheme item in list)
			{
				if (item.Matches(libraryTheme) || libraryTheme.Matches(item))
				{
					return item;
				}
			}
		}
		foreach (LibraryTheme libraryTheme2 in themeToProvideNewLibraryThemeFor.LibraryThemes)
		{
			foreach (LibraryTheme item2 in list)
			{
				if (item2.MatchesSecondTry(libraryTheme2) || libraryTheme2.MatchesSecondTry(item2))
				{
					return item2;
				}
			}
		}
		foreach (LibraryTheme libraryTheme3 in themeToProvideNewLibraryThemeFor.LibraryThemes)
		{
			foreach (LibraryTheme item3 in list)
			{
				if (item3.MatchesThirdTry(libraryTheme3) || libraryTheme3.MatchesThirdTry(item3))
				{
					return item3;
				}
			}
		}
		return RuntimeThemeGenerator.Current.GenerateRuntimeLibraryTheme(themeToProvideNewLibraryThemeFor.BaseColorScheme, themeToProvideNewLibraryThemeFor.PrimaryAccentColor, themeToProvideNewLibraryThemeFor.IsHighContrast, this);
	}

	protected virtual bool IsPotentialThemeResourceDictionary(DictionaryEntry dictionaryEntry)
	{
		if (!(dictionaryEntry.Key is string text) || text.IndexOf("/themes/", StringComparison.OrdinalIgnoreCase) == -1 || !text.EndsWith(".baml", StringComparison.OrdinalIgnoreCase) || text.EndsWith("generic.baml", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		return true;
	}

	protected virtual bool ResourceNamesMatch(string resourceName, string value)
	{
		if (resourceName.Equals(value, StringComparison.OrdinalIgnoreCase) || (resourceName.StartsWith(assemblyName, StringComparison.OrdinalIgnoreCase) && resourceName.EndsWith(value, StringComparison.OrdinalIgnoreCase)))
		{
			return true;
		}
		return false;
	}

	public virtual string PrepareXamlContent(RuntimeThemeGenerator runtimeThemeGenerator, string xamlContent, RuntimeThemeColorValues runtimeThemeColorValues)
	{
		xamlContent = XamlThemeHelper.FixXamlReaderXmlNsIssue(xamlContent);
		return xamlContent;
	}

	public virtual void PrepareRuntimeThemeResourceDictionary(RuntimeThemeGenerator runtimeThemeGenerator, ResourceDictionary resourceDictionary, RuntimeThemeColorValues runtimeThemeColorValues)
	{
	}

	public LibraryTheme CreateRuntimeLibraryTheme(ResourceDictionary resourceDictionary, RuntimeThemeColorValues runtimeThemeColorValues)
	{
		return new LibraryTheme(resourceDictionary, this);
	}
}
