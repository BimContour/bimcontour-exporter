using System.Windows;
using System.Windows.Controls;

namespace MaterialDesignThemes.Wpf;

internal class ColorZone : ContentControl
{
	public static readonly DependencyProperty ModeProperty;

	public static readonly DependencyProperty CornerRadiusProperty;

	public ColorZoneMode Mode
	{
		get
		{
			return (ColorZoneMode)GetValue(ModeProperty);
		}
		set
		{
			SetValue(ModeProperty, value);
		}
	}

	public CornerRadius CornerRadius
	{
		get
		{
			return (CornerRadius)GetValue(CornerRadiusProperty);
		}
		set
		{
			SetValue(CornerRadiusProperty, value);
		}
	}

	static ColorZone()
	{
		ModeProperty = DependencyProperty.Register("Mode", typeof(ColorZoneMode), typeof(ColorZone), new PropertyMetadata(ColorZoneMode.Standard));
		CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(ColorZone), new PropertyMetadata(default(CornerRadius)));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ColorZone), new FrameworkPropertyMetadata(typeof(ColorZone)));
	}
}
