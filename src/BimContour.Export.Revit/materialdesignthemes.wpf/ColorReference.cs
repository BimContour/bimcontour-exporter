using System;
using System.Windows.Media;

namespace MaterialDesignThemes.Wpf;

internal readonly record struct ColorReference(ThemeColorReference ThemeReference, Color? Color)
{
	public static ColorReference SecondaryLight { get; } = new ColorReference(ThemeColorReference.SecondaryLight, null);

	public static ColorReference SecondaryMid { get; } = new ColorReference(ThemeColorReference.SecondaryMid, null);

	public static ColorReference SecondaryDark { get; } = new ColorReference(ThemeColorReference.SecondaryDark, null);

	public static ColorReference PrimaryLight { get; } = new ColorReference(ThemeColorReference.PrimaryLight, null);

	public static ColorReference PrimaryMid { get; } = new ColorReference(ThemeColorReference.PrimaryMid, null);

	public static ColorReference PrimaryDark { get; } = new ColorReference(ThemeColorReference.PrimaryDark, null);

	public static implicit operator ColorReference(Color color)
	{
		return new ColorReference(ThemeColorReference.None, color);
	}

	public static implicit operator ColorReference(ThemeColorReference @ref)
	{
		return new ColorReference(@ref, null);
	}

	public static implicit operator Color(ColorReference color)
	{
		return color.Color ?? throw new InvalidOperationException("ColorReference does not contain any color");
	}
}
