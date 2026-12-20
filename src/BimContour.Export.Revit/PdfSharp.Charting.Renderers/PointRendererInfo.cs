using System;
using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class PointRendererInfo : RendererInfo
{
	public Point Point;

	public XPen LineFormat;

	public XBrush FillFormat;

	public void Check()
	{
		if (Point == null || LineFormat == null || FillFormat == null)
		{
			throw new InvalidOperationException(PSCSR.RenderInfoNotInitialized(typeof(PointRendererInfo)));
		}
	}
}
