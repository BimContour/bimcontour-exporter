using System.Windows;
using System.Windows.Controls;

namespace MaterialDesignThemes.Wpf;

internal class CheckBoxAssist
{
	private const double DefaultCheckBoxSize = 18.0;

	public static readonly DependencyProperty CheckBoxSizeProperty = DependencyProperty.RegisterAttached("CheckBoxSize", typeof(double), typeof(CheckBoxAssist), new PropertyMetadata(18.0));

	public static double GetCheckBoxSize(CheckBox element)
	{
		return (double)element.GetValue(CheckBoxSizeProperty);
	}

	public static void SetCheckBoxSize(CheckBox element, double checkBoxSize)
	{
		element.SetValue(CheckBoxSizeProperty, checkBoxSize);
	}
}
