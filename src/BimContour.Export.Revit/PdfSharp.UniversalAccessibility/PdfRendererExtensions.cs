using System;
using PdfSharp.Drawing;
using PdfSharp.Drawing.Pdf;

namespace PdfSharp.UniversalAccessibility;

internal static class PdfRendererExtensions
{
	public static void BeginTextMode(XGraphics gfx)
	{
		XGraphicsPdfRenderer obj = (gfx._renderer as XGraphicsPdfRenderer) ?? throw new InvalidOperationException("Current renderer must be an XGraphicsPdfRenderer.");
		obj.BeginPage();
		obj.BeginTextMode();
	}

	public static void BeginGraphicMode(XGraphics gfx)
	{
		XGraphicsPdfRenderer obj = (gfx._renderer as XGraphicsPdfRenderer) ?? throw new InvalidOperationException("Current renderer must be an XGraphicsPdfRenderer.");
		obj.BeginPage();
		obj.BeginGraphicMode();
	}

	public static bool IsInTextMode(XGraphics gfx)
	{
		return ((gfx._renderer as XGraphicsPdfRenderer) ?? throw new InvalidOperationException("Current renderer must be an XGraphicsPdfRenderer.")).IsInTextMode();
	}
}
