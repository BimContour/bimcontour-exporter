using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Markup;

namespace BimContour.Export.Revit.Views;

public partial class DataProjectView : Window
{
	private const int GWL_STYLE = -16;

	private const int WS_SYSMENU = 524288;

	[DllImport("user32.dll", SetLastError = true)]
	private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

	[DllImport("user32.dll")]
	private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

	public DataProjectView()
	{
		Loaded += ToolWindow_Loaded;
		InitializeComponent();
	}

	private void ToolWindow_Loaded(object sender, RoutedEventArgs e)
	{
		IntPtr handle = new WindowInteropHelper(this).Handle;
		SetWindowLong(handle, -16, GetWindowLong(handle, -16) & -524289);
	}

}
