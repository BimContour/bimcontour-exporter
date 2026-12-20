using System.Diagnostics;
using System.Windows.Media;
using MaterialDesignColors.ColorManipulation;

namespace MaterialDesignColors;

[DebuggerDisplay("Color: {Color}; Foreground: {ForegroundColor}")]
internal readonly struct ColorPair(Color color, Color? foregroundColor)
{
	public Color Color => color;

	public Color? ForegroundColor => foregroundColor;

	public static implicit operator ColorPair(Color color)
	{
		return new ColorPair(color, null);
	}

	public ColorPair(Color color)
		: this(color, null)
	{
	}

	public Color GetForegroundColor()
	{
		return ForegroundColor ?? Color.ContrastingForegroundColor();
	}
}
