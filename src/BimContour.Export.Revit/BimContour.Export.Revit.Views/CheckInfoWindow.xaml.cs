using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using BimContour.Export.Revit.Localization;
using BimContour.Export.Revit.Models.CheckInfo;
using BimContour.Export.Revit.Models.Tree;
using BimContour.Export.Revit.Utils.Converters;
using BimContour.Export.Revit.ViewModels.CheckInfo;

namespace BimContour.Export.Revit.Views;

public partial class CheckInfoWindow : Window
{
	public CheckInfoWindow(CheckInfoViewModel viewModel)
	{
		InitializeComponent();
		DataContext = viewModel;
		Title = (LocalizationManager.Instance.Localize("CheckInfoTitle") as string) ?? "Информация о проверке";
		BuildColumns(viewModel);
		Loaded += (object _, RoutedEventArgs __) =>
		{
			ExpandAll();
		};
		CheckInfoTree.MouseDoubleClick += CheckInfoTree_OnMouseDoubleClick;
	}

	public static void ShowModeless(CheckInfoViewModel viewModel)
	{
		CheckInfoWindow checkInfoWindow = new CheckInfoWindow(viewModel);
		checkInfoWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
		checkInfoWindow.ShowInTaskbar = false;
		new WindowInteropHelper(checkInfoWindow).Owner = Process.GetCurrentProcess().MainWindowHandle;
		checkInfoWindow.Show();
	}

	private void CheckInfoTree_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
	{
		if (DataContext is CheckInfoViewModel checkInfoViewModel && checkInfoViewModel.DoubleClickCommand.CanExecute(CheckInfoTree))
		{
			checkInfoViewModel.DoubleClickCommand.Execute(CheckInfoTree);
		}
	}

	private void BuildColumns(CheckInfoViewModel vm)
	{
		GridView gridView = new GridView();
		switch (vm.Mode)
		{
		case CheckInfoMode.Analysis:
			gridView.Columns.Add(CreateTreeColumn(string.Empty, 260.0));
			gridView.Columns.Add(CreateTextColumn(L("PositionCodeColumn", "Номер позиции"), "PositionCode", 110.0));
			gridView.Columns.Add(CreateTextColumn(L("PositionNameColumn", "Название позиции"), "PositionName", 160.0));
			gridView.Columns.Add(CreateWrappedTextColumn(L("ControlPointDescriptionColumn", "Описание контрольной точки"), "Description", 550.0));
			break;
		case CheckInfoMode.Complex:
			gridView.Columns.Add(CreateTreeColumn());
			gridView.Columns.Add(CreateTextColumn(L("TestNameColumn", "Название теста"), "TestName", 220.0));
			break;
		case CheckInfoMode.Collision:
			gridView.Columns.Add(CreateTreeColumn());
			foreach (string attributeColumnName in vm.AttributeColumnNames)
			{
				gridView.Columns.Add(CreateAttributeColumn(attributeColumnName, 120.0));
			}
			gridView.Columns.Add(CreateTextColumn(L("CollisionCheckTypeLabel", "Тип проверки"), "CheckType", 120.0));
			gridView.Columns.Add(CreateTextColumn(L("MethodOfCheckLabel", "Способ проверки"), "CheckMethod", 140.0));
			gridView.Columns.Add(CreateTextColumn(L("ToleranceColumn", "Допуск"), "Tolerance", 80.0));
			gridView.Columns.Add(CreateTextColumn(L("LevelLabel", "Уровень"), "LevelName", 100.0));
			gridView.Columns.Add(CreateTextColumn(L("DistanceLabel", "Расстояние"), "Distance", 90.0));
			gridView.Columns.Add(CreateTextColumn(L("CollisionVolumeLabel", "Объем коллизии (м3)"), "Volume", 120.0));
			gridView.Columns.Add(CreateTextColumn(L("StatusLabel", "Статус"), "Status", 100.0));
			gridView.Columns.Add(CreateTextColumn(L("ResponsibleLabel", "Ответственный"), "Responsible", 120.0));
			gridView.Columns.Add(CreateWrappedTextColumn(L("CommentLabel", "Комментарий"), "Comment", 550.0));
			break;
		}
		CheckInfoTree.View = gridView;
	}

	private static GridViewColumn CreateTreeColumn(string header = null, double width = 280.0)
	{
		FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(StackPanel));
		frameworkElementFactory.SetValue(StackPanel.OrientationProperty, Orientation.Horizontal);
		FrameworkElementFactory child = new FrameworkElementFactory(typeof(RowExpander));
		frameworkElementFactory.AppendChild(child);
		FrameworkElementFactory frameworkElementFactory2 = new FrameworkElementFactory(typeof(TextBlock));
		frameworkElementFactory2.SetBinding(TextBlock.TextProperty, new Binding("Name"));
		frameworkElementFactory2.SetValue(TextBlock.TextWrappingProperty, TextWrapping.NoWrap);
		frameworkElementFactory2.SetValue(TextBlock.TextTrimmingProperty, TextTrimming.CharacterEllipsis);
		frameworkElementFactory.AppendChild(frameworkElementFactory2);
		return new GridViewColumn
		{
			Header = (header ?? (LocalizationManager.Instance.Localize("ElementsColumn") as string) ?? "Элементы"),
			Width = width,
			CellTemplate = new DataTemplate
			{
				VisualTree = frameworkElementFactory
			}
		};
	}

	private static GridViewColumn CreateTextColumn(string header, string property, double width)
	{
		FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(TextBlock));
		frameworkElementFactory.SetBinding(TextBlock.TextProperty, new Binding(property));
		frameworkElementFactory.SetValue(TextBlock.TextWrappingProperty, TextWrapping.NoWrap);
		frameworkElementFactory.SetValue(TextBlock.TextTrimmingProperty, TextTrimming.CharacterEllipsis);
		frameworkElementFactory.SetValue(FrameworkElement.MarginProperty, new Thickness(4.0, 0.0, 4.0, 0.0));
		return new GridViewColumn
		{
			Header = header,
			Width = width,
			CellTemplate = new DataTemplate
			{
				VisualTree = frameworkElementFactory
			}
		};
	}

	private static GridViewColumn CreateWrappedTextColumn(string header, string property, double width)
	{
		FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(TextBlock));
		frameworkElementFactory.SetBinding(TextBlock.TextProperty, new Binding(property));
		frameworkElementFactory.SetValue(TextBlock.TextWrappingProperty, TextWrapping.Wrap);
		frameworkElementFactory.SetValue(FrameworkElement.MarginProperty, new Thickness(4.0, 2.0, 4.0, 2.0));
		frameworkElementFactory.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Top);
		return new GridViewColumn
		{
			Header = header,
			Width = width,
			CellTemplate = new DataTemplate
			{
				VisualTree = frameworkElementFactory
			}
		};
	}

	private static GridViewColumn CreateAttributeColumn(string attrName, double width)
	{
		FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(TextBlock));
		frameworkElementFactory.SetBinding(TextBlock.TextProperty, new Binding(".")
		{
			Converter = CheckInfoAttributeConverter.Instance,
			ConverterParameter = attrName
		});
		frameworkElementFactory.SetValue(TextBlock.TextWrappingProperty, TextWrapping.Wrap);
		frameworkElementFactory.SetValue(FrameworkElement.MarginProperty, new Thickness(4.0, 0.0, 4.0, 0.0));
		return new GridViewColumn
		{
			Header = attrName,
			Width = width,
			CellTemplate = new DataTemplate
			{
				VisualTree = frameworkElementFactory
			}
		};
	}

	private static string L(string key, string fallback)
	{
		return (LocalizationManager.Instance.Localize(key) as string) ?? fallback;
	}

	private void ExpandAll()
	{
		if (CheckInfoTree.Model == null)
		{
			return;
		}
		foreach (TreeNode node in CheckInfoTree.Nodes)
		{
			ExpandRecursive(node);
		}
	}

	private static void ExpandRecursive(TreeNode node)
	{
		node.IsExpanded = true;
		foreach (TreeNode node2 in node.Nodes)
		{
			ExpandRecursive(node2);
		}
	}

}
