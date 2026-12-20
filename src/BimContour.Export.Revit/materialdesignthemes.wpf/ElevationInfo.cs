using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media.Effects;

namespace MaterialDesignThemes.Wpf;

internal static class ElevationInfo
{
	private static readonly IDictionary<Elevation, DropShadowEffect?> ShadowsDictionary;

	static ElevationInfo()
	{
		ResourceDictionary resourceDictionary = new ResourceDictionary
		{
			Source = new Uri("pack://application:,,,/MaterialDesignThemes.Wpf;component/Themes/MaterialDesignTheme.Shadows.xaml", UriKind.Absolute)
		};
		ShadowsDictionary = new Dictionary<Elevation, DropShadowEffect>
		{
			{
				Elevation.Dp0,
				null
			},
			{
				Elevation.Dp1,
				resourceDictionary["MaterialDesignElevationShadow1"] as DropShadowEffect
			},
			{
				Elevation.Dp2,
				resourceDictionary["MaterialDesignElevationShadow2"] as DropShadowEffect
			},
			{
				Elevation.Dp3,
				resourceDictionary["MaterialDesignElevationShadow3"] as DropShadowEffect
			},
			{
				Elevation.Dp4,
				resourceDictionary["MaterialDesignElevationShadow4"] as DropShadowEffect
			},
			{
				Elevation.Dp5,
				resourceDictionary["MaterialDesignElevationShadow5"] as DropShadowEffect
			},
			{
				Elevation.Dp6,
				resourceDictionary["MaterialDesignElevationShadow6"] as DropShadowEffect
			},
			{
				Elevation.Dp7,
				resourceDictionary["MaterialDesignElevationShadow7"] as DropShadowEffect
			},
			{
				Elevation.Dp8,
				resourceDictionary["MaterialDesignElevationShadow8"] as DropShadowEffect
			},
			{
				Elevation.Dp12,
				resourceDictionary["MaterialDesignElevationShadow12"] as DropShadowEffect
			},
			{
				Elevation.Dp16,
				resourceDictionary["MaterialDesignElevationShadow16"] as DropShadowEffect
			},
			{
				Elevation.Dp24,
				resourceDictionary["MaterialDesignElevationShadow24"] as DropShadowEffect
			}
		};
	}

	public static DropShadowEffect? GetDropShadow(Elevation elevation)
	{
		return ShadowsDictionary[elevation];
	}
}
