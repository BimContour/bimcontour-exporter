using System;
using PdfSharp.Fonts;
using PdfSharp.Internal;
using PdfSharp.Logging;

namespace PdfSharp.Diagnostics;

internal static class PdfSharpCore
{
	public static void ResetAll()
	{
		Capabilities.ResetAll();
		GlobalFontSettings.ResetAll();
		PdfSharpLogHost.ResetLogging();
		Globals.Global.RecreateGlobals();
		if (FontFactory.HasFontSources)
		{
			throw new InvalidOperationException("Internal error.");
		}
	}

	public static void ResetFontManagement()
	{
		GlobalFontSettings.ResetAll(calledFromResetFontManagement: true);
		Globals.Global.IncrementVersion();
	}
}
