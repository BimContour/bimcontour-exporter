using System.Windows;

namespace MahApps.Metro.Controls;

internal class FontIcon : IconElement
{
	public static readonly DependencyProperty GlyphProperty;

	public string Glyph
	{
		get
		{
			return (string)GetValue(GlyphProperty);
		}
		set
		{
			SetValue(GlyphProperty, value);
		}
	}

	static FontIcon()
	{
		GlyphProperty = DependencyProperty.Register("Glyph", typeof(string), typeof(FontIcon), new FrameworkPropertyMetadata(string.Empty));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(FontIcon), new FrameworkPropertyMetadata(typeof(FontIcon)));
	}
}
