using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MahApps.Metro.Controls;

internal static class EyeDropperHelper
{
	private const int SRCCOPY = 13369376;

	private const int CAPTUREBLT = 1073741824;

	[DllImport("gdi32.dll")]
	private static extern bool BitBlt(IntPtr hdcDest, int nxDest, int nyDest, int nWidth, int nHeight, IntPtr hdcSrc, int nXSrc, int nYSrc, int dwRop);

	[DllImport("gdi32.dll")]
	private static extern IntPtr CreateCompatibleBitmap(IntPtr hdc, int width, int nHeight);

	[DllImport("gdi32.dll")]
	private static extern IntPtr CreateCompatibleDC(IntPtr hdc);

	[DllImport("gdi32.dll")]
	private static extern IntPtr DeleteDC(IntPtr hdc);

	[DllImport("gdi32.dll")]
	private static extern IntPtr DeleteObject(IntPtr hObject);

	[DllImport("user32.dll")]
	private static extern IntPtr GetDesktopWindow();

	[DllImport("user32.dll")]
	private static extern IntPtr GetWindowDC(IntPtr hWnd);

	[DllImport("user32.dll")]
	private static extern bool ReleaseDC(IntPtr hWnd, IntPtr hDc);

	[DllImport("user32.dll")]
	private static extern IntPtr GetDC(IntPtr hwnd);

	[DllImport("gdi32.dll")]
	private static extern uint GetPixel(IntPtr hdc, int nXPos, int nYPos);

	[DllImport("gdi32.dll")]
	private static extern IntPtr SelectObject(IntPtr hdc, IntPtr hObject);

	public static BitmapSource CaptureRegion(Int32Rect region)
	{
		IntPtr desktopWindow = GetDesktopWindow();
		IntPtr windowDC = GetWindowDC(desktopWindow);
		IntPtr intPtr = CreateCompatibleDC(windowDC);
		IntPtr intPtr2 = CreateCompatibleBitmap(windowDC, region.Width, region.Height);
		IntPtr hObject = SelectObject(intPtr, intPtr2);
		bool flag = BitBlt(intPtr, 0, 0, region.Width, region.Height, windowDC, region.X, region.Y, 1087111200);
		BitmapSource bitmapSource;
		try
		{
			if (!flag)
			{
				throw new Win32Exception();
			}
			bitmapSource = Imaging.CreateBitmapSourceFromHBitmap(intPtr2, IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
		}
		finally
		{
			SelectObject(intPtr, hObject);
			DeleteObject(intPtr2);
			DeleteDC(intPtr);
			ReleaseDC(desktopWindow, windowDC);
		}
		bitmapSource.Freeze();
		return bitmapSource;
	}

	public static Color GetPixelColor(Point point)
	{
		IntPtr dC = GetDC(IntPtr.Zero);
		uint pixel = GetPixel(dC, (int)Math.Round(point.X), (int)Math.Round(point.Y));
		ReleaseDC(IntPtr.Zero, dC);
		return Color.FromRgb((byte)(pixel & 0xFF), (byte)((pixel & 0xFF00) >> 8), (byte)((pixel & 0xFF0000) >> 16));
	}
}
