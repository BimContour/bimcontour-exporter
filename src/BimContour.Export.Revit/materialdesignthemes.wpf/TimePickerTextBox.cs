using System.Windows;
using System.Windows.Controls;

namespace MaterialDesignThemes.Wpf;

internal class TimePickerTextBox : TextBox
{
	static TimePickerTextBox()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(TimePickerTextBox), new FrameworkPropertyMetadata(typeof(TimePickerTextBox)));
	}
}
