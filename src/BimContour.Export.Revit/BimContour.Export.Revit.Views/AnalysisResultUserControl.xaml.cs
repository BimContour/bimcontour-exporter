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

namespace BimContour.Export.Revit.Views;

public partial class AnalysisResultUserControl : UserControl, IDockablePaneProvider
{
	public static DockablePaneId PaneId => new DockablePaneId(new Guid("0bd671a2-2c99-47ca-8899-9712e5fb1e73"));

	public static string PaneName => "Импорт";

	public AnalysisResultUserControl()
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

}
