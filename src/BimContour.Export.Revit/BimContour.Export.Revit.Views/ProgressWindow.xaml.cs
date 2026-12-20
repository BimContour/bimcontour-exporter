using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;

namespace BimContour.Export.Revit.Views;

public partial class ProgressWindow : Window
{
	public ProgressWindow()
	{
		InitializeComponent();
	}

	private void UIElement_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		Dispatcher?.Invoke(Close);
	}
}
