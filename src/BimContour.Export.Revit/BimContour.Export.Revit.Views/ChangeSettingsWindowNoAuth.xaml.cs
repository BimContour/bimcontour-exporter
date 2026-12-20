using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using BimContour.Export.Revit.Utils;
using BimContour.Export.Revit.ViewModels;

namespace BimContour.Export.Revit.Views;

public partial class ChangeSettingsWindowNoAuth : Window
{
	private readonly Regex _numberRegex = new Regex("^[0-9]+[.]?[0-9]*$");

	public ChangeSettingsWindowNoAuth()
	{
		InitializeComponent();
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		Width = ActualWidth;
		MinWidth = Width;
		SettingsTabControlHeightHelper.FitToTallestTab(MainTabControl);
		SizeToContent = SizeToContent.Height;
	}

	private void Ok_OnMouseLeftButtonUp(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		Dispatcher?.Invoke(Close);
	}

	private void Cancel_OnMouseLeftButtonUp(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Dispatcher?.Invoke(Close);
	}

	private void SelectFolder_OnClick(object sender, RoutedEventArgs e)
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.ShowNewFolderButton = true;
		if (folderBrowserDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
		{
			SettingsStorage.Instance.Export.LocalPathToSaveExportModel = folderBrowserDialog.SelectedPath;
		}
	}

	private void OpenSheetFilterSettings_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (DataContext is ChangeSettingsViewModel changeSettingsViewModel)
		{
			SheetFilterSettingsWindowViewModel sheetFilterSettingsWindowViewModel = new SheetFilterSettingsWindowViewModel(changeSettingsViewModel.SheetFilterRules, changeSettingsViewModel.SheetParameterNames, changeSettingsViewModel.ExportAllSheetsOnBatchExport);
			if (new SheetFilterSettingsWindow
			{
				Owner = this,
				DataContext = sheetFilterSettingsWindowViewModel
			}.ShowDialog() == true)
			{
				changeSettingsViewModel.ExportAllSheetsOnBatchExport = sheetFilterSettingsWindowViewModel.ExportSheets;
				changeSettingsViewModel.SheetFilterRules = sheetFilterSettingsWindowViewModel.RulesEditor.GetRulesForPersist();
			}
		}
	}

	private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		System.Windows.Controls.TextBox textBox = sender as System.Windows.Controls.TextBox;
		string input = textBox.Text.Insert(textBox.CaretIndex, e.Text);
		e.Handled = !_numberRegex.IsMatch(input);
	}

	private void TextBox_Pasting(object sender, DataObjectPastingEventArgs e)
	{
		if (e.DataObject.GetDataPresent(System.Windows.DataFormats.Text))
		{
			string input = (string)e.DataObject.GetData(System.Windows.DataFormats.Text);
			if (!_numberRegex.IsMatch(input))
			{
				e.CancelCommand();
			}
		}
		else
		{
			e.CancelCommand();
		}
	}

}
