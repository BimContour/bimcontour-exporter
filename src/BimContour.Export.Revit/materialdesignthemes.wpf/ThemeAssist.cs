using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace MaterialDesignThemes.Wpf;

internal static class ThemeAssist
{
	internal static readonly DependencyProperty TriggerBrushProperty = DependencyProperty.RegisterAttached("TriggerBrush", typeof(Brush), typeof(ThemeAssist), new PropertyMetadata(null));

	public static readonly DependencyProperty ThemeProperty = DependencyProperty.RegisterAttached("Theme", typeof(BaseTheme), typeof(ThemeAssist), new PropertyMetadata(BaseTheme.Inherit, OnThemeChanged));

	internal static Brush GetTriggerColor(DependencyObject obj)
	{
		return (Brush)obj.GetValue(TriggerBrushProperty);
	}

	internal static void SetTriggerBrush(DependencyObject obj, Brush value)
	{
		obj.SetValue(TriggerBrushProperty, value);
	}

	public static BaseTheme GetTheme(DependencyObject obj)
	{
		return (BaseTheme)obj.GetValue(ThemeProperty);
	}

	public static void SetTheme(DependencyObject obj, BaseTheme value)
	{
		obj.SetValue(ThemeProperty, value);
	}

	public static void ChangeTheme(ResourceDictionary resourceDictionary, BaseTheme newTheme)
	{
		if (resourceDictionary == null)
		{
			throw new ArgumentNullException("resourceDictionary");
		}
		string resourceDictionarySource = GetResourceDictionarySource(BaseTheme.Light);
		string resourceDictionarySource2 = GetResourceDictionarySource(BaseTheme.Dark);
		foreach (ResourceDictionary item in resourceDictionary.MergedDictionaries.ToList())
		{
			if (string.Equals(item.Source?.ToString(), resourceDictionarySource, StringComparison.OrdinalIgnoreCase))
			{
				resourceDictionary.MergedDictionaries.Remove(item);
			}
			else if (string.Equals(item.Source?.ToString(), resourceDictionarySource2, StringComparison.OrdinalIgnoreCase))
			{
				resourceDictionary.MergedDictionaries.Remove(item);
			}
		}
		string resourceDictionarySource3 = GetResourceDictionarySource(newTheme);
		if (resourceDictionarySource3 != null)
		{
			resourceDictionary.MergedDictionaries.Add(new ResourceDictionary
			{
				Source = new Uri(resourceDictionarySource3)
			});
		}
	}

	private static void OnThemeChanged(DependencyObject @do, DependencyPropertyChangedEventArgs e)
	{
		if (@do is FrameworkElement frameworkElement && e.NewValue is BaseTheme newTheme)
		{
			ChangeTheme(frameworkElement.Resources, newTheme);
		}
	}

	private static string? GetResourceDictionarySource(BaseTheme theme)
	{
		return theme switch
		{
			BaseTheme.Light => "pack://application:,,,/MaterialDesignThemes.Wpf;component/Themes/MaterialDesignTheme.Light.xaml", 
			BaseTheme.Dark => "pack://application:,,,/MaterialDesignThemes.Wpf;component/Themes/MaterialDesignTheme.Dark.xaml", 
			_ => null, 
		};
	}
}
