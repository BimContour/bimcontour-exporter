using System.Windows;

namespace MaterialDesignThemes.Wpf;

internal class ScaleHost : FrameworkElement
{
	public static readonly DependencyProperty ScaleProperty = DependencyProperty.Register("Scale", typeof(double), typeof(ScaleHost), new PropertyMetadata(0.0));

	public double Scale
	{
		get
		{
			return (double)GetValue(ScaleProperty);
		}
		set
		{
			SetValue(ScaleProperty, value);
		}
	}
}
