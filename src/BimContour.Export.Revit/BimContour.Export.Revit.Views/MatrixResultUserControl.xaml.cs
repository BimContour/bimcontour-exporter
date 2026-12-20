using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using Autodesk.Revit.UI;
using BimContour.Export.Revit.Models.Tree;
using BimContour.Export.Revit.Utils;
using BimContour.Export.Revit.ViewModels.ImportCollisions;

namespace BimContour.Export.Revit.Views;

public partial class MatrixResultUserControl : UserControl, IDockablePaneProvider
{
	public static DockablePaneId PaneId => new DockablePaneId(new Guid("F798F6FA-7ED7-4750-ABB3-752B22AD10FE"));

	public static string PaneName => "Импорт коллизий";

	public MatrixResultUserControl()
	{
		InitializeComponent();
	}

	private void TreeList_OnPreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
	{
		TreeListSelectionHelper.SelectItemUnderMouse(e.OriginalSource as DependencyObject, sender as TreeList);
	}

	public void SetupDockablePane(DockablePaneProviderData data)
	{
		data.VisibleByDefault = false;
		data.FrameworkElement = this;
		data.InitialState = new DockablePaneState();
		data.InitialState.DockPosition = DockPosition.Left;
	}

	private void Expander_Expanded(object sender, RoutedEventArgs e)
	{
		if (sender == AllFilterExpander)
		{
			ExpanderRow.Height = new GridLength(1.0, GridUnitType.Star);
		}
	}

	private void Expander_Collapsed(object sender, RoutedEventArgs e)
	{
		if (sender == AllFilterExpander)
		{
			ExpanderRow.Height = GridLength.Auto;
		}
	}

	private void Expander_Expanded1(object sender, RoutedEventArgs e)
	{
		e.Handled = true;
	}

	private void Expander_Collapsed1(object sender, RoutedEventArgs e)
	{
		e.Handled = true;
	}

	private void Slider_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (DataContext is MatrixResultViewModel { PointConflict: not null } matrixResultViewModel)
		{
			matrixResultViewModel.TrimViewByConflictPoint(matrixResultViewModel.BoxDimension, matrixResultViewModel.PointConflict);
		}
	}

}
