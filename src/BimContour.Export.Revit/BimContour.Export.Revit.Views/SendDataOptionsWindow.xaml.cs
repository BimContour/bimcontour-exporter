using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using BimContour.Export.Revit.ViewModels.Destinations;
using BimContour.Export.Revit.ViewModels.SendData;

namespace BimContour.Export.Revit.Views;

public partial class SendDataOptionsWindow : Window
{
	private struct RECT
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	private const double ExpandedBaseMinHeight = 520.0;

	public SendDataOptionsWindow(SendDataOptionsViewModel viewModel)
	{
		InitializeComponent();
		DataContext = viewModel;
		viewModel.RequestClose += (bool? ok) =>
		{
			DialogResult = ok;
		};
		viewModel.PropertyChanged += OnViewModelPropertyChanged;
		Loaded += (object _, RoutedEventArgs _) =>
		{
			UpdateWindowSizeBehavior();
		};
	}

	private void OnViewModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		bool flag;
		switch (e.PropertyName)
		{
		case "IsSheetListStretching":
		case "Export2D":
		case "Export3D":
		case "IsModelVersionSelectorVisible":
		case "IsAttach2DInfoVisible":
		case "DestinationSelection":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			UpdateWindowSizeBehavior();
		}
	}

	private void UpdateWindowSizeBehavior()
	{
		object dataContext = DataContext;
		SendDataOptionsViewModel vm = dataContext as SendDataOptionsViewModel;
		if (vm != null)
		{
			ApplyWindowSizeBehavior(vm);
			Dispatcher.BeginInvoke((Action)(() =>
			{
				ApplyWindowSizeBehavior(vm);
				CenterOnOwner();
			}), DispatcherPriority.Loaded);
		}
	}

	private void ApplyWindowSizeBehavior(SendDataOptionsViewModel vm)
	{
		if (vm.IsSheetListStretching)
		{
			MinHeight = 520.0 + EstimateDestinationBlockHeight(vm);
			SizeToContent = SizeToContent.Manual;
			if (Height < MinHeight || double.IsNaN(Height))
			{
				Height = MinHeight;
			}
		}
		else
		{
			MinHeight = ComputeCompactMinHeight(vm);
			SizeToContent = SizeToContent.Height;
			Height = double.NaN;
		}
		ClampHeightToWorkArea();
		CenterOnOwner();
	}

	private void ClampHeightToWorkArea()
	{
		double num = Math.Max(MinHeight, SystemParameters.WorkArea.Height - 48.0);
		if (!double.IsNaN(Height) && Height > num)
		{
			Height = num;
		}
		if (MaxHeight > num)
		{
			MaxHeight = num;
		}
	}

	private void CenterOnOwner()
	{
		double num = ((ActualWidth > 0.0) ? ActualWidth : Width);
		double num2 = ((ActualHeight > 0.0) ? ActualHeight : Height);
		if (!double.IsNaN(num) && !double.IsNaN(num2) && !(num <= 0.0) && !(num2 <= 0.0))
		{
			Rect rect = GetOwnerBoundsInDip() ?? SystemParameters.WorkArea;
			Left = rect.Left + Math.Max(0.0, (rect.Width - num) / 2.0);
			Top = rect.Top + Math.Max(0.0, (rect.Height - num2) / 2.0);
			Rect workArea = SystemParameters.WorkArea;
			if (Left + num > workArea.Right)
			{
				Left = Math.Max(workArea.Left, workArea.Right - num);
			}
			if (Top + num2 > workArea.Bottom)
			{
				Top = Math.Max(workArea.Top, workArea.Bottom - num2);
			}
			if (Left < workArea.Left)
			{
				Left = workArea.Left;
			}
			if (Top < workArea.Top)
			{
				Top = workArea.Top;
			}
		}
	}

	private Rect? GetOwnerBoundsInDip()
	{
		IntPtr owner = new WindowInteropHelper(this).Owner;
		if (owner == IntPtr.Zero || !GetWindowRect(owner, out var lpRect))
		{
			return null;
		}
		PresentationSource presentationSource = PresentationSource.FromVisual(this);
		if (presentationSource?.CompositionTarget == null)
		{
			return new Rect(lpRect.Left, lpRect.Top, lpRect.Right - lpRect.Left, lpRect.Bottom - lpRect.Top);
		}
		Matrix transformFromDevice = presentationSource.CompositionTarget.TransformFromDevice;
		Point point = transformFromDevice.Transform(new Point(lpRect.Left, lpRect.Top));
		Point point2 = transformFromDevice.Transform(new Point(lpRect.Right, lpRect.Bottom));
		return new Rect(point, point2);
	}

	private static double ComputeCompactMinHeight(SendDataOptionsViewModel vm)
	{
		double num = 160.0;
		if (vm.Export2D)
		{
			num += 44.0;
		}
		if (vm.IsModelVersionSelectorVisible)
		{
			num += 36.0;
		}
		if (vm.IsAttach2DInfoVisible)
		{
			num += 52.0;
		}
		return num + EstimateDestinationBlockHeight(vm);
	}

	private static double EstimateDestinationBlockHeight(SendDataOptionsViewModel vm)
	{
		DestinationSelectionViewModel destinationSelection = vm.DestinationSelection;
		if (destinationSelection == null || !destinationSelection.IsVisible)
		{
			return 0.0;
		}
		return 90 + (vm.DestinationSelection.Pickers?.Count ?? 0) * 70;
	}

	private void AllSheetsSelectCheckBox_OnClick(object sender, RoutedEventArgs e)
	{
		if (DataContext is SendDataOptionsViewModel sendDataOptionsViewModel)
		{
			sendDataOptionsViewModel.ToggleSelectAllSheets();
		}
	}

	[DllImport("user32.dll")]
	private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

}
