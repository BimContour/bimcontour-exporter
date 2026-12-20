using System;

namespace ControlzEx.Native;

[Obsolete("Use this element with caution and only if you know what you are doing. It's only meant to be used internally by MahApps.Metro and Fluent.Ribbon. Breaking changes might occur anytime without prior warning.")]
internal static class Constants
{
	[Flags]
	[CLSCompliant(false)]
	public enum RedrawWindowFlags : uint
	{
		Invalidate = 1u,
		InternalPaint = 2u,
		Erase = 4u,
		Validate = 8u,
		NoInternalPaint = 0x10u,
		NoErase = 0x20u,
		NoChildren = 0x40u,
		AllChildren = 0x80u,
		UpdateNow = 0x100u,
		EraseNow = 0x200u,
		Frame = 0x400u,
		NoFrame = 0x800u
	}

	public const int GCLP_HBRBACKGROUND = -10;

	[CLSCompliant(false)]
	public const uint TPM_RETURNCMD = 256u;

	[CLSCompliant(false)]
	public const uint TPM_LEFTBUTTON = 0u;

	[CLSCompliant(false)]
	public const uint SYSCOMMAND = 274u;

	public const int MF_GRAYED = 1;

	public const int MF_BYCOMMAND = 0;

	public const int MF_ENABLED = 0;

	public const int VK_SHIFT = 16;

	public const int VK_CONTROL = 17;

	public const int VK_MENU = 18;

	[CLSCompliant(false)]
	public const uint MAPVK_VK_TO_VSC = 0u;

	[CLSCompliant(false)]
	public const uint MAPVK_VSC_TO_VK = 1u;

	[CLSCompliant(false)]
	public const uint MAPVK_VK_TO_CHAR = 2u;

	[CLSCompliant(false)]
	public const uint MAPVK_VSC_TO_VK_EX = 3u;

	[CLSCompliant(false)]
	public const uint MAPVK_VK_TO_VSC_EX = 4u;

	public static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);

	public static readonly IntPtr HWND_NOTOPMOST = new IntPtr(-2);

	public static readonly IntPtr HWND_TOP = new IntPtr(0);

	public static readonly IntPtr HWND_BOTTOM = new IntPtr(1);

	public const int CC_ANYCOLOR = 256;
}
