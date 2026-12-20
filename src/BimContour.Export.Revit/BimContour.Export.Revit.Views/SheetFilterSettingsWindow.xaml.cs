using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;

namespace BimContour.Export.Revit.Views;

public partial class SheetFilterSettingsWindow : Window
{
	public SheetFilterSettingsWindow()
	{
		InitializeComponent();
	}

	private void Ok_OnClick(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		Close();
	}

	private void Cancel_OnClick(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}

}
