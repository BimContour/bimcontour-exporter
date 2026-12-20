using PdfSharp.Drawing;
using PdfSharp.Internal;

namespace PdfSharp.Charting.Renderers;

internal class LineFormatRenderer
{
	private readonly XGraphics _gfx;

	private readonly XPen? _pen;

	public LineFormatRenderer(XGraphics gfx, LineFormat? lineFormat, double defaultWidth)
	{
		_gfx = gfx;
		bool flag = false;
		double num = 0.0;
		if (lineFormat != null)
		{
			num = lineFormat.Width.Point;
			if (DoubleUtil.IsZero(num) && !lineFormat.Color.IsEmpty)
			{
				num = defaultWidth;
			}
			flag = lineFormat.Visible || num > 0.0 || !lineFormat.Color.IsEmpty;
		}
		if (flag && lineFormat != null)
		{
			_pen = new XPen(lineFormat.Color, num)
			{
				DashStyle = lineFormat.DashStyle
			};
		}
	}

	public LineFormatRenderer(XGraphics gfx, LineFormat lineFormat)
		: this(gfx, lineFormat, 0.0)
	{
	}

	public LineFormatRenderer(XGraphics gfx, XPen? pen)
	{
		_gfx = gfx;
		_pen = pen;
	}

	public void DrawLine(XPoint pt0, XPoint pt1)
	{
		if (_pen != null)
		{
			_gfx.DrawLine(_pen, pt0, pt1);
		}
	}

	public void DrawRectangle(XRect rect)
	{
		if (_pen != null)
		{
			_gfx.DrawRectangle(_pen, rect);
		}
	}

	public void DrawPath(XGraphicsPath path)
	{
		if (_pen != null)
		{
			_gfx.DrawPath(_pen, path);
		}
	}
}
