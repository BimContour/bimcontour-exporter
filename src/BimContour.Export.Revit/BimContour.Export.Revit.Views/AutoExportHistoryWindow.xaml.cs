using System.Windows;
using System.Windows.Markup;
using BimContour.Export.Revit.ViewModels.ExportBySchedule;

namespace BimContour.Export.Revit.Views;

public partial class AutoExportHistoryWindow : Window
{
	public AutoExportHistoryWindow(AutoExportHistoryViewModel viewModel)
	{
		InitializeComponent();
		DataContext = viewModel;
	}

	private void CloseButton_Click(object sender, RoutedEventArgs e)
	{
		Close();
	}
}
