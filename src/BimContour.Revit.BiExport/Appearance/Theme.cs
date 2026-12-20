using System.Collections;
using System.Windows;
using Wpf.Ui;
using Wpf.Ui.Appearance;
using MediaColor = System.Windows.Media.Color;

namespace BimContour.Revit.BiExport.Appearance;

/// <summary>
///     Applies the WPF-UI Fluent theme to the exporter window, matching the current Revit theme.
///     Revit owns its WPF Application, so the theme dictionaries are copied into the window
///     resources at the front (same approach as BimContour.Revit.Ui in the plugin template).
/// </summary>
public static class Theme
{
    /// <summary>BimContour brand blue used for primary actions instead of the Windows system accent.</summary>
    public static readonly MediaColor BrandAccent = MediaColor.FromRgb(0x11, 0x8D, 0xFF);

    public static readonly MediaColor BrandAccentPrimary = MediaColor.FromRgb(0x11, 0x8D, 0xFF);

    public static readonly MediaColor BrandAccentSecondary = MediaColor.FromRgb(0x0B, 0x6F, 0xCB);

    public static readonly MediaColor BrandAccentTertiary = MediaColor.FromRgb(0xE8, 0xF3, 0xFF);

    public static void Apply(Window window) => Apply(window, ResolveTheme());

    public static void Apply(Window window, ApplicationTheme theme)
    {
        ApplicationThemeManager.Apply(theme);
        ApplicationAccentColorManager.Apply(BrandAccent, BrandAccentPrimary, BrandAccentSecondary, BrandAccentTertiary);
        var source = UiApplication.Current.Resources;
        for (var index = source.MergedDictionaries.Count - 1; index >= 0; index--)
        {
            var dictionary = source.MergedDictionaries[index];
            if (dictionary.Source is null) continue;
            window.Resources.MergedDictionaries.Insert(0, new ResourceDictionary { Source = dictionary.Source });
        }

        foreach (DictionaryEntry entry in source)
            window.Resources[entry.Key] = entry.Value;
    }

    public static ApplicationTheme ResolveTheme()
    {
#if REVIT2024_OR_GREATER
        return Autodesk.Revit.UI.UIThemeManager.CurrentTheme == Autodesk.Revit.UI.UITheme.Dark
            ? ApplicationTheme.Dark
            : ApplicationTheme.Light;
#else
        return ApplicationTheme.Light;
#endif
    }
}
