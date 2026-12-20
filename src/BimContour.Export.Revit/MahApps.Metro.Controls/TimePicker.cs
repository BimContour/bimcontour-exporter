using System;
using System.Globalization;
using System.Windows;
using System.Windows.Threading;

namespace MahApps.Metro.Controls;

internal class TimePicker : TimePickerBase
{
	static TimePicker()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(TimePicker), new FrameworkPropertyMetadata(typeof(TimePicker)));
	}

	public TimePicker()
	{
		IsDatePickerVisible = false;
	}

	protected override void FocusElementAfterIsDropDownOpenChanged()
	{
		if (hourInput != null)
		{
			Dispatcher.BeginInvoke(DispatcherPriority.Input, (Action)(() =>
			{
				hourInput.Focus();
			}));
		}
	}

	protected override void SetSelectedDateTime()
	{
		if (textBox == null)
		{
			return;
		}
		if (DateTime.TryParse(textBox.Text, SpecificCultureInfo, DateTimeStyles.None, out var result))
		{
			SetCurrentValue(TimePickerBase.SelectedDateTimeProperty, SelectedDateTime.GetValueOrDefault().Date + result.TimeOfDay);
			return;
		}
		SetCurrentValue(TimePickerBase.SelectedDateTimeProperty, null);
		if (!SelectedDateTime.HasValue)
		{
			WriteValueToTextBox();
		}
	}
}
