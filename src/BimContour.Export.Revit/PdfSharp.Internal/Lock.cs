using System.Threading;
using Microsoft.Extensions.Logging;
using PdfSharp.Logging;

namespace PdfSharp.Internal;

internal static class Lock
{
	private static readonly object GdiPlusLock = new object();

	private static int _gdiPlusLockCount;

	private static readonly object FontFactoryLock = new object();

	private static int _fontFactoryLockCount;

	public static bool IsGdiPlusLockedByCurrentThread => Monitor.IsEntered(GdiPlusLock);

	public static bool IsFontFactoryLockedByCurrentThread => Monitor.IsEntered(FontFactoryLock);

	public static void EnterGdiPlus()
	{
		Monitor.Enter(GdiPlusLock);
		_gdiPlusLockCount++;
		if (IsFontFactoryLockedByCurrentThread)
		{
			PdfSharpLogHost.Logger.LogCritical("Entered GDI+ lock while FontFactory lock is also taken.");
		}
	}

	public static void ExitGdiPlus()
	{
		Interlocked.Decrement(ref _gdiPlusLockCount);
		Monitor.Exit(GdiPlusLock);
	}

	public static bool IsGdiPlusLookTaken()
	{
		return _gdiPlusLockCount > 0;
	}

	public static void EnterFontFactory()
	{
		Monitor.Enter(FontFactoryLock);
		_fontFactoryLockCount++;
		if (IsGdiPlusLockedByCurrentThread)
		{
			PdfSharpLogHost.Logger.LogCritical("Entered FontFactory lock while GDI+ lock is also taken.");
		}
	}

	public static void ExitFontFactory()
	{
		_fontFactoryLockCount--;
		Monitor.Exit(FontFactoryLock);
	}

	public static bool IsFontFactoryLookTaken()
	{
		return _fontFactoryLockCount > 0;
	}
}
