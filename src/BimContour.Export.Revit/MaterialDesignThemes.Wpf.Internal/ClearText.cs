using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace MaterialDesignThemes.Wpf.Internal;

internal static class ClearText
{
	public static readonly RoutedCommand ClearCommand = new RoutedCommand();

	public static readonly DependencyProperty HandlesClearCommandProperty = DependencyProperty.RegisterAttached("HandlesClearCommand", typeof(bool), typeof(ClearText), new PropertyMetadata(false, OnHandlesClearCommandChanged));

	public static bool GetHandlesClearCommand(DependencyObject obj)
	{
		return (bool)obj.GetValue(HandlesClearCommandProperty);
	}

	public static void SetHandlesClearCommand(DependencyObject obj, bool value)
	{
		obj.SetValue(HandlesClearCommandProperty, value);
	}

	private static void OnHandlesClearCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (!(d is UIElement uIElement))
		{
			return;
		}
		if ((bool)e.NewValue)
		{
			uIElement.CommandBindings.Add(new CommandBinding(ClearCommand, OnClearCommand));
			return;
		}
		for (int num = uIElement.CommandBindings.Count - 1; num >= 0; num--)
		{
			if (uIElement.CommandBindings[num].Command == ClearCommand)
			{
				uIElement.CommandBindings.RemoveAt(num);
			}
		}
		static void OnClearCommand(object sender, ExecutedRoutedEventArgs e2)
		{
			if (!(sender is DatePicker datePicker))
			{
				if (!(sender is TimePicker timePicker))
				{
					if (!(sender is TextBox textBox))
					{
						if (!(sender is ComboBox comboBox))
						{
							if (!(sender is RichTextBox richTextBox))
							{
								if (sender is PasswordBox passwordBox)
								{
									passwordBox.Password = null;
								}
							}
							else
							{
								richTextBox.Document.Blocks.Clear();
							}
						}
						else
						{
							comboBox.SetCurrentValue(ComboBox.TextProperty, null);
							comboBox.SetCurrentValue(Selector.SelectedItemProperty, null);
						}
					}
					else
					{
						textBox.SetCurrentValue(TextBox.TextProperty, null);
					}
				}
				else
				{
					timePicker.SetCurrentValue(TimePicker.SelectedTimeProperty, null);
					timePicker.Clear();
				}
			}
			else
			{
				datePicker.SetCurrentValue(DatePicker.SelectedDateProperty, null);
				datePicker.Text = string.Empty;
			}
			e2.Handled = true;
		}
	}
}
