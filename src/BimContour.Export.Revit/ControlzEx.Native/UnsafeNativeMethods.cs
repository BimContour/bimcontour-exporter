using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using ControlzEx.Standard;

namespace ControlzEx.Native;

[SuppressUnmanagedCodeSecurity]
[Obsolete("Use this element with caution and only if you know what you are doing. It's only meant to be used internally by MahApps.Metro and Fluent.Ribbon. Breaking changes might occur anytime without prior warning.")]
internal static class UnsafeNativeMethods
{
	[DllImport("user32")]
	internal static extern IntPtr MonitorFromWindow([In] IntPtr handle, [In] MonitorOptions flags);

	[DllImport("user32", CharSet = CharSet.Unicode, EntryPoint = "LoadStringW", ExactSpelling = true, SetLastError = true)]
	[CLSCompliant(false)]
	public static extern int LoadString([Optional][In] SafeLibraryHandle hInstance, [In] uint uID, [Out] StringBuilder lpBuffer, [In] int nBufferMax);

	[DllImport("user32", CharSet = CharSet.Auto, ExactSpelling = true)]
	internal static extern bool IsWindow([Optional][In] IntPtr hWnd);

	[DllImport("kernel32", CharSet = CharSet.Unicode, EntryPoint = "LoadLibraryW", ExactSpelling = true, SetLastError = true)]
	public static extern SafeLibraryHandle LoadLibrary([In][MarshalAs(UnmanagedType.LPWStr)] string lpFileName);

	[DllImport("kernel32")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool FreeLibrary([In] IntPtr hModule);

	[DllImport("user32.dll")]
	public static extern bool ReleaseCapture();

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	public static extern int GetKeyNameText(int lParam, [Out][MarshalAs(UnmanagedType.LPWStr)] StringBuilder str, int size);
}
