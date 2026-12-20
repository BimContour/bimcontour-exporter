using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using MahApps.Metro.Behaviors;

namespace MahApps.Metro.Controls;

internal static class MahAppsCommands
{
	public static ICommand ClearControlCommand { get; }

	static MahAppsCommands()
	{
		ClearControlCommand = new RoutedUICommand("Clear", "ClearControlCommand", typeof(MahAppsCommands));
		CommandManager.RegisterClassCommandBinding(typeof(Window), new CommandBinding(ClearControlCommand, (object sender, ExecutedRoutedEventArgs args) =>
		{
			ClearControl(args);
		}, (object sender, CanExecuteRoutedEventArgs args) =>
		{
			CanClearControl(args);
		}));
	}

	private static void CanClearControl(CanExecuteRoutedEventArgs args)
	{
		if (args.Handled || !(args.OriginalSource is DependencyObject dependencyObject) || !TextBoxHelper.GetClearTextButton(dependencyObject))
		{
			return;
		}
		args.CanExecute = true;
		if (!(dependencyObject is DatePicker element))
		{
			if (!(dependencyObject is TimePickerBase timePickerBase))
			{
				if (!(dependencyObject is TextBoxBase textBoxBase))
				{
					if (dependencyObject is ComboBox comboBox)
					{
						args.CanExecute = !comboBox.IsReadOnly;
					}
				}
				else
				{
					args.CanExecute = !textBoxBase.IsReadOnly;
				}
			}
			else
			{
				args.CanExecute = !timePickerBase.IsReadOnly;
			}
		}
		else
		{
			args.CanExecute = !ControlsHelper.GetIsReadOnly(element);
		}
	}

	public static void ClearControl(ExecutedRoutedEventArgs args)
	{
		if (args.Handled || !(args.OriginalSource is DependencyObject dependencyObject) || !TextBoxHelper.GetClearTextButton(dependencyObject))
		{
			return;
		}
		if (!(dependencyObject is RichTextBox { Document: var document } richTextBox))
		{
			if (!(dependencyObject is DatePicker datePicker))
			{
				if (!(dependencyObject is TimePickerBase timePickerBase))
				{
					if (!(dependencyObject is TextBox textBox))
					{
						if (!(dependencyObject is PasswordBox passwordBox))
						{
							if (dependencyObject is ComboBox comboBox)
							{
								if (comboBox.IsEditable)
								{
									comboBox.SetCurrentValue(ComboBox.TextProperty, null);
									comboBox.GetBindingExpression(ComboBox.TextProperty)?.UpdateSource();
								}
								comboBox.SetCurrentValue(Selector.SelectedItemProperty, null);
								comboBox.GetBindingExpression(Selector.SelectedItemProperty)?.UpdateSource();
							}
						}
						else
						{
							passwordBox.Clear();
							passwordBox.GetBindingExpression(PasswordBoxBindingBehavior.PasswordProperty)?.UpdateSource();
						}
					}
					else
					{
						textBox.Clear();
						textBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
					}
				}
				else
				{
					timePickerBase.SetCurrentValue(TimePickerBase.SelectedDateTimeProperty, null);
					timePickerBase.GetBindingExpression(TimePickerBase.SelectedDateTimeProperty)?.UpdateSource();
				}
			}
			else
			{
				datePicker.SetCurrentValue(DatePicker.SelectedDateProperty, null);
				datePicker.SetCurrentValue(DatePicker.TextProperty, null);
				datePicker.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
			}
		}
		else
		{
			document?.Blocks?.Clear();
			richTextBox.Selection?.Select(richTextBox.CaretPosition, richTextBox.CaretPosition);
		}
	}
}
