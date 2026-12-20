using System;
using System.Linq;
using System.Windows;

namespace MaterialDesignThemes.Wpf;

internal class PaletteHelper
{
	public virtual Theme GetTheme()
	{
		if (Application.Current == null)
		{
			throw new InvalidOperationException("Cannot get theme outside of a WPF application. Use ResourceDictionaryExtensions.GetTheme on the appropriate resource dictionary instead.");
		}
		return GetResourceDictionary().GetTheme();
	}

	public virtual void SetTheme(Theme theme)
	{
		if (theme == null)
		{
			throw new ArgumentNullException("theme");
		}
		if (Application.Current == null)
		{
			throw new InvalidOperationException("Cannot set theme outside of a WPF application. Use ResourceDictionaryExtensions.SetTheme on the appropriate resource dictionary instead.");
		}
		GetResourceDictionary().SetTheme(theme);
		RecreateThemeDictionaries();
	}

	public virtual IThemeManager? GetThemeManager()
	{
		if (Application.Current == null)
		{
			throw new InvalidOperationException("Cannot get ThemeManager outside of a WPF application. Use ResourceDictionaryExtensions.GetThemeManager on the appropriate resource dictionary instead.");
		}
		return GetResourceDictionary().GetThemeManager();
	}

	private static ResourceDictionary GetResourceDictionary()
	{
		return Application.Current.Resources.MergedDictionaries.FirstOrDefault((ResourceDictionary x) => x is IMaterialDesignThemeDictionary) ?? Application.Current.Resources;
	}

	private void RecreateThemeDictionaries()
	{
		ResourceDictionary resources = Application.Current.Resources;
		bool flag = default;
		for (int i = 0; i < resources.MergedDictionaries.Count; i++)
		{
			ResourceDictionary resourceDictionary = resources.MergedDictionaries[i];
			object obj = resourceDictionary["MaterialDesign.Resources.RecreateOnThemeChange"];
			int num;
			if (obj is bool)
			{
				flag = (bool)obj;
				num = 1;
			}
			else
			{
				num = 0;
			}
			if (((uint)num & (flag ? 1u : 0u)) != 0)
			{
				resources.MergedDictionaries.RemoveAt(i);
				resources.MergedDictionaries.Insert(i, new ResourceDictionary
				{
					Source = resourceDictionary.Source
				});
			}
		}
	}
}
