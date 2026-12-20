using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;

namespace BimContour.Export.Revit.Views;

public partial class SetMetaModelInfoWindow : Window
{
	public SetMetaModelInfoWindow()
	{
		InitializeComponent();
	}

	private void Ok_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		DialogResult = true;
		Dispatcher?.Invoke(Close);
	}

	private void Cancel_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		DialogResult = false;
		Dispatcher?.Invoke(Close);
	}
}
