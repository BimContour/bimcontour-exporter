using System.Windows;
using System.Windows.Media.Effects;

namespace MaterialDesignThemes.Wpf;

internal static class ElevationAssist
{
	public static readonly DependencyProperty ElevationProperty = DependencyProperty.RegisterAttached("Elevation", typeof(Elevation), typeof(ElevationAssist), new FrameworkPropertyMetadata(Elevation.Dp0, FrameworkPropertyMetadataOptions.AffectsRender));

	public static void SetElevation(DependencyObject element, Elevation value)
	{
		element.SetValue(ElevationProperty, value);
	}

	public static Elevation GetElevation(DependencyObject element)
	{
		return (Elevation)element.GetValue(ElevationProperty);
	}

	public static DropShadowEffect? GetDropShadow(Elevation elevation)
	{
		return ElevationInfo.GetDropShadow(elevation);
	}
}
