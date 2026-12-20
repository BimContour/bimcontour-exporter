using System.Windows;
using System.Windows.Controls.Primitives;

namespace MaterialDesignThemes.Wpf;

internal class RatingBarButton : ButtonBase
{
	private static readonly DependencyPropertyKey ValuePropertyKey;

	public static readonly DependencyProperty ValueProperty;

	public int Value
	{
		get
		{
			return (int)GetValue(ValueProperty);
		}
		internal set
		{
			SetValue(ValuePropertyKey, value);
		}
	}

	static RatingBarButton()
	{
		ValuePropertyKey = DependencyProperty.RegisterReadOnly("Value", typeof(int), typeof(RatingBarButton), new PropertyMetadata(0));
		ValueProperty = ValuePropertyKey.DependencyProperty;
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(RatingBarButton), new FrameworkPropertyMetadata(typeof(RatingBarButton)));
	}
}
