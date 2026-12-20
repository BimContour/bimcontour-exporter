using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media.Effects;

namespace MaterialDesignThemes.Wpf.Converters;

internal class ShadowConverter : IValueConverter
{
	public static readonly ShadowConverter Instance = new ShadowConverter();

	public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		if (value is Elevation)
		{
			return Clone(Convert((Elevation)value));
		}
		return null;
	}

	public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	public static DropShadowEffect? Convert(Elevation elevation)
	{
		return ElevationAssist.GetDropShadow(elevation);
	}

	private static DropShadowEffect? Clone(DropShadowEffect? dropShadowEffect)
	{
		if (dropShadowEffect == null)
		{
			return null;
		}
		return new DropShadowEffect
		{
			BlurRadius = dropShadowEffect.BlurRadius,
			Color = dropShadowEffect.Color,
			Direction = dropShadowEffect.Direction,
			Opacity = dropShadowEffect.Opacity,
			RenderingBias = dropShadowEffect.RenderingBias,
			ShadowDepth = dropShadowEffect.ShadowDepth
		};
	}
}
