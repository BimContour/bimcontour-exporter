using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using BimContour.Export.Revit.Models.Destinations;
using BimContour.Export.Revit.ViewModels.Destinations;

namespace BimContour.Export.Revit.Views;

public partial class SendDestinationWindow : Window
{
	public DestinationSelectionViewModel ViewModel { get; }

	public ExportDestinationsSelection Selection { get; private set; }

	public SendDestinationWindow(DestinationSelectionViewModel viewModel, string confirmButtonText = null)
	{
		InitializeComponent();
		ViewModel = viewModel;
		DataContext = viewModel;
		if (!string.IsNullOrWhiteSpace(confirmButtonText))
		{
			ConfirmButton.Content = confirmButtonText;
		}
	}

	private void Cancel_OnClick(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}

	private void Upload_OnClick(object sender, RoutedEventArgs e)
	{
		Selection = ViewModel.BuildSelection();
		DialogResult = true;
		Close();
	}

}
