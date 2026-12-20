using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using BimContour.Export.Revit.Models.ExportBySchedule;
using BimContour.Export.Revit.ViewModels.ExportBySchedule;

namespace BimContour.Export.Revit.Views;

public partial class ChangeSettingsExportByScheduleWindow : Window
{
	private string _previousValidIntervalText;

	private static readonly Regex _validTimeOfSentRegex = new Regex("^(?:[01]?\\d|2[0-3]):[0-5]\\d$");

	private static readonly Regex _allowedCharRegex = new Regex("^[0-9:]$");

	public ChangeSettingsExportByScheduleWindow()
	{
		InitializeComponent();
		Loaded += OnLoaded;
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		ClampWindowToWorkArea();
	}

	private void ClampWindowToWorkArea()
	{
		Rect workArea = SystemParameters.WorkArea;
		double num = Math.Max(MinWidth, workArea.Width - 32.0);
		if (Width > num)
		{
			Width = num;
		}
		if (Left + Width > workArea.Right)
		{
			Left = Math.Max(workArea.Left, workArea.Right - Width);
		}
		if (Top + Height > workArea.Bottom)
		{
			Top = Math.Max(workArea.Top, workArea.Bottom - Height);
		}
	}

	private void IntervalTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		if (!char.IsDigit(e.Text, 0))
		{
			e.Handled = true;
			return;
		}
		TextBox textBox = sender as TextBox;
		string fullTextAfterInput = GetFullTextAfterInput(textBox, e.Text);
		e.Handled = !IsValidPositiveInteger(fullTextAfterInput);
	}

	private void IntervalTextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		TextBox textBox = (TextBox)sender;
		if (string.IsNullOrEmpty(textBox.Text))
		{
			return;
		}
		if (IsValidPositiveInteger(textBox.Text))
		{
			_previousValidIntervalText = textBox.Text;
			return;
		}
		int val = textBox.CaretIndex - 1;
		if (_previousValidIntervalText != null)
		{
			textBox.Text = _previousValidIntervalText;
		}
		else if (textBox?.DataContext is ExportEntity exportEntity)
		{
			textBox.Text = exportEntity.Interval.ToString();
		}
		else
		{
			textBox.Text = "1";
		}
		textBox.CaretIndex = Math.Max(0, val);
	}

	private void IntervalTextBox_Pasting(object sender, DataObjectPastingEventArgs e)
	{
		if (e.DataObject.GetDataPresent(typeof(string)))
		{
			string text = (string)e.DataObject.GetData(typeof(string));
			if (!text.All(char.IsDigit))
			{
				e.CancelCommand();
				return;
			}
			TextBox textBox = sender as TextBox;
			string fullTextAfterInput = GetFullTextAfterInput(textBox, text);
			if (!IsValidPositiveInteger(fullTextAfterInput))
			{
				e.CancelCommand();
			}
		}
		else
		{
			e.CancelCommand();
		}
	}

	private void IntervalTextBox_LostFocus(object sender, RoutedEventArgs e)
	{
		TextBox textBox = sender as TextBox;
		if (textBox?.DataContext is ExportEntity exportEntity && DataContext is ViewModel)
		{
			string text = textBox.Text;
			if (IsValidPositiveInteger(text))
			{
				exportEntity.Interval = int.Parse(text);
				BindingOperations.GetBindingExpression(textBox, TextBox.TextProperty)?.UpdateSource();
			}
			else
			{
				textBox.Text = exportEntity.Interval.ToString();
			}
		}
	}

	private void IntervalTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Space)
		{
			e.Handled = true;
		}
	}

	private string GetFullTextAfterInput(TextBox textBox, string input)
	{
		string text = textBox.Text;
		int selectionStart = textBox.SelectionStart;
		int selectionLength = textBox.SelectionLength;
		return text.Substring(0, selectionStart) + input + text.Substring(selectionStart + selectionLength);
	}

	private bool IsValidPositiveInteger(string text)
	{
		if (int.TryParse(text, out var result) && result > 0)
		{
			return result <= 999;
		}
		return false;
	}

	private void TimeOfSentTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		e.Handled = !_allowedCharRegex.IsMatch(e.Text);
	}

	private void TimeOfSentTextBox_Pasting(object sender, DataObjectPastingEventArgs e)
	{
		if (e.DataObject.GetDataPresent(typeof(string)))
		{
			string input = (string)e.DataObject.GetData(typeof(string));
			if (!_validTimeOfSentRegex.IsMatch(input))
			{
				e.CancelCommand();
			}
		}
		else
		{
			e.CancelCommand();
		}
	}

	private void TimeOfSentTextBox_LostFocus(object sender, RoutedEventArgs e)
	{
		TextBox textBox = (TextBox)sender;
		string text = textBox.Text;
		if (textBox?.DataContext is ExportEntity exportEntity)
		{
			if (_validTimeOfSentRegex.IsMatch(text))
			{
				textBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
			}
			else
			{
				textBox.Text = exportEntity.TimeOfSent.ToString("hh\\:mm");
			}
		}
	}

	private void CloseDaysPopupButton_Click(object sender, RoutedEventArgs e)
	{
		if (sender is Button { CommandParameter: Popup commandParameter } button)
		{
			if (button.DataContext is ExportEntity exportEntity)
			{
				exportEntity.ValidateAndRestoreSelectedDays();
			}
			commandParameter.IsOpen = false;
		}
	}

}
