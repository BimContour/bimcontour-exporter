using System.Windows;
using System.Windows.Controls;

namespace MaterialDesignThemes.Wpf;

internal class DataGridTextColumn : System.Windows.Controls.DataGridTextColumn
{
	public int MaxLength { get; set; }

	protected override object? PrepareCellForEdit(FrameworkElement? editingElement, RoutedEventArgs editingEventArgs)
	{
		if (editingElement is TextBox textBox)
		{
			textBox.MaxLength = MaxLength;
			textBox.SelectionStart = textBox.Text.Length;
		}
		editingElement?.Focus();
		return null;
	}
}
