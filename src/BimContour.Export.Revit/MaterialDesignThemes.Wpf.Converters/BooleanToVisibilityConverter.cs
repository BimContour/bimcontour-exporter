using System.Windows;

namespace MaterialDesignThemes.Wpf.Converters;

internal sealed class BooleanToVisibilityConverter : BooleanConverter<Visibility>
{
	public BooleanToVisibilityConverter()
		: base(Visibility.Visible, Visibility.Collapsed)
	{
	}
}
