using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BimContour.Export.Revit.Models.Destinations;
using BimContour.Export.Revit.ViewModels.Destinations;

namespace BimContour.Export.Revit.Views.Controls;

public partial class DestinationSelectionControl : UserControl
{
	public DestinationSelectionControl()
	{
		InitializeComponent();
	}

	private void TreeView_OnSelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
	{
		if (e.NewValue is DestinationTreeNode parameter && sender is FrameworkElement { DataContext: DestinationPickerViewModel dataContext })
		{
			dataContext.SelectNodeCommand.Execute(parameter);
		}
	}
}
