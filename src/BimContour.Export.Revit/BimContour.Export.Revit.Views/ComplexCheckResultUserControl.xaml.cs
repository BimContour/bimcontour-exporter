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

public partial class ComplexCheckResultUserControl : UserControl, IDockablePaneProvider
{
	public static DockablePaneId PaneId => new DockablePaneId(new Guid("5d03d4a9-3913-4c6b-899a-43456cf79aec"));

	public static string PaneName => "Импорт КП";

	public ComplexCheckResultUserControl()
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
