using System;
using PdfSharp.Internal;

namespace PdfSharp.Drawing;

internal sealed class XGraphicsPath
{
	private XFillMode _fillMode;

	internal CoreGraphicsPath CorePath;

	private const string AddStringMessage = "AddString: Converting a string into a graphical path is not available in CORE build.";

	public XFillMode FillMode
	{
		get
		{
			return _fillMode;
		}
		set
		{
			_fillMode = value;
		}
	}

	public XGraphicsPathInternals Internals => new XGraphicsPathInternals(this);

	public XGraphicsPath()
	{
		CorePath = new CoreGraphicsPath();
	}

	public XGraphicsPath Clone()
	{
		XGraphicsPath result = (XGraphicsPath)MemberwiseClone();
		CorePath = new CoreGraphicsPath(CorePath);
		return result;
	}

	public void AddLine(XPoint pt1, XPoint pt2)
	{
		AddLine(pt1.X, pt1.Y, pt2.X, pt2.Y);
	}

	public void AddLine(double x1, double y1, double x2, double y2)
	{
		CorePath.MoveOrLineTo(x1, y1);
		CorePath.LineTo(x2, y2, closeSubpath: false);
	}

	public void AddLines(XPoint[] points)
	{
		if (points == null)
		{
			throw new ArgumentNullException("points");
		}
		int num = points.Length;
		if (num != 0)
		{
			CorePath.MoveOrLineTo(points[0].X, points[0].Y);
			for (int i = 1; i < num; i++)
			{
				CorePath.LineTo(points[i].X, points[i].Y, closeSubpath: false);
			}
		}
	}

	public void AddBezier(XPoint pt1, XPoint pt2, XPoint pt3, XPoint pt4)
	{
		AddBezier(pt1.X, pt1.Y, pt2.X, pt2.Y, pt3.X, pt3.Y, pt4.X, pt4.Y);
	}

	public void AddBezier(double x1, double y1, double x2, double y2, double x3, double y3, double x4, double y4)
	{
		CorePath.MoveOrLineTo(x1, y1);
		CorePath.BezierTo(x2, y2, x3, y3, x4, y4, closeSubpath: false);
	}

	public void AddBeziers(XPoint[] points)
	{
		if (points == null)
		{
			throw new ArgumentNullException("points");
		}
		int num = points.Length;
		if (num < 4)
		{
			throw new ArgumentException("At least four points required for bezier curve.", "points");
		}
		if ((num - 1) % 3 != 0)
		{
			throw new ArgumentException("Invalid number of points for bezier curve. Number must fulfil 4+3n.", "points");
		}
		CorePath.MoveOrLineTo(points[0].X, points[0].Y);
		for (int i = 1; i < num; i += 3)
		{
			CorePath.BezierTo(points[i].X, points[i].Y, points[i + 1].X, points[i + 1].Y, points[i + 2].X, points[i + 2].Y, closeSubpath: false);
		}
	}

	public void AddCurve(XPoint[] points)
	{
		AddCurve(points, 0.5);
	}

	public void AddCurve(XPoint[] points, double tension)
	{
		if (points.Length < 2)
		{
			throw new ArgumentException("AddCurve requires two or more points.", "points");
		}
		CorePath.AddCurve(points, tension);
	}

	public void AddCurve(XPoint[] points, int offset, int numberOfSegments, double tension)
	{
		throw new NotImplementedException("AddCurve not yet implemented.");
	}

	public void AddArc(XRect rect, double startAngle, double sweepAngle)
	{
		AddArc(rect.X, rect.Y, rect.Width, rect.Height, startAngle, sweepAngle);
	}

	public void AddArc(double x, double y, double width, double height, double startAngle, double sweepAngle)
	{
		CorePath.AddArc(x, y, width, height, startAngle, sweepAngle);
	}

	public void AddArc(XPoint point1, XPoint point2, XSize size, double rotationAngle, bool isLargeArg, XSweepDirection sweepDirection)
	{
		CorePath.AddArc(point1, point2, size, rotationAngle, isLargeArg, sweepDirection);
	}

	public void AddRectangle(XRect rect)
	{
		CorePath.MoveTo(rect.X, rect.Y);
		CorePath.LineTo(rect.X + rect.Width, rect.Y, closeSubpath: false);
		CorePath.LineTo(rect.X + rect.Width, rect.Y + rect.Height, closeSubpath: false);
		CorePath.LineTo(rect.X, rect.Y + rect.Height, closeSubpath: true);
		CorePath.CloseSubpath();
	}

	public void AddRectangle(double x, double y, double width, double height)
	{
		AddRectangle(new XRect(x, y, width, height));
	}

	public void AddRectangles(XRect[] rects)
	{
		int num = rects.Length;
		for (int i = 0; i < num; i++)
		{
			AddRectangle(rects[i]);
		}
	}

	public void AddRoundedRectangle(double x, double y, double width, double height, double ellipseWidth, double ellipseHeight)
	{
		double num = ellipseWidth / 2.0;
		double num2 = ellipseHeight / 2.0;
		CorePath.MoveTo(x + width - num, y);
		CorePath.QuadrantArcTo(x + width - num, y + num2, num, num2, 1, clockwise: true);
		CorePath.LineTo(x + width, y + height - num2, closeSubpath: false);
		CorePath.QuadrantArcTo(x + width - num, y + height - num2, num, num2, 4, clockwise: true);
		CorePath.LineTo(x + num, y + height, closeSubpath: false);
		CorePath.QuadrantArcTo(x + num, y + height - num2, num, num2, 3, clockwise: true);
		CorePath.LineTo(x, y + num2, closeSubpath: false);
		CorePath.QuadrantArcTo(x + num, y + num2, num, num2, 2, clockwise: true);
		CorePath.CloseSubpath();
	}

	public void AddEllipse(XRect rect)
	{
		AddEllipse(rect.X, rect.Y, rect.Width, rect.Height);
	}

	public void AddEllipse(double x, double y, double width, double height)
	{
		double num = width / 2.0;
		double num2 = height / 2.0;
		double x2 = x + num;
		double y2 = y + num2;
		CorePath.MoveTo(x + num, y);
		CorePath.QuadrantArcTo(x2, y2, num, num2, 1, clockwise: true);
		CorePath.QuadrantArcTo(x2, y2, num, num2, 4, clockwise: true);
		CorePath.QuadrantArcTo(x2, y2, num, num2, 3, clockwise: true);
		CorePath.QuadrantArcTo(x2, y2, num, num2, 2, clockwise: true);
		CorePath.CloseSubpath();
	}

	public void AddPolygon(XPoint[] points)
	{
		int num = points.Length;
		if (num != 0)
		{
			CorePath.MoveTo(points[0].X, points[0].Y);
			for (int i = 0; i < num - 1; i++)
			{
				CorePath.LineTo(points[i].X, points[i].Y, closeSubpath: false);
			}
			CorePath.LineTo(points[num - 1].X, points[num - 1].Y, closeSubpath: true);
			CorePath.CloseSubpath();
		}
	}

	public void AddPie(XRect rect, double startAngle, double sweepAngle)
	{
		AddPie(rect.X, rect.Y, rect.Width, rect.Height, startAngle, sweepAngle);
	}

	public void AddPie(double x, double y, double width, double height, double startAngle, double sweepAngle)
	{
		DiagnosticsHelper.HandleNotImplemented("AddPie: This operation is not yet implemented in CORE build.", Capabilities.Action.PathOperations);
	}

	public void AddClosedCurve(XPoint[] points)
	{
		AddClosedCurve(points, 0.5);
	}

	public void AddClosedCurve(XPoint[] points, double tension)
	{
		if (points == null)
		{
			throw new ArgumentNullException("points");
		}
		int num = points.Length;
		if (num != 0)
		{
			if (num < 2)
			{
				throw new ArgumentException("Not enough points.", "points");
			}
			DiagnosticsHelper.HandleNotImplemented("AddClosedCurve: This operation is not yet implemented in CORE build.", Capabilities.Action.PathOperations);
		}
	}

	public void AddPath(XGraphicsPath path, bool connect)
	{
		DiagnosticsHelper.HandleNotImplemented("AddPath: This operation is not yet implemented in CORE build.", Capabilities.Action.PathOperations);
	}

	public void AddString(string s, XFontFamily family, XFontStyleEx style, double emSize, XPoint origin, XStringFormat format)
	{
		try
		{
			DiagnosticsHelper.HandleNotImplemented("AddString: Converting a string into a graphical path is not available in CORE build.", Capabilities.Action.GlyphsToPath);
		}
		catch
		{
			throw;
		}
	}

	public void AddString(string s, XFontFamily family, XFontStyleEx style, double emSize, XRect layoutRect, XStringFormat format)
	{
		if (s == null)
		{
			throw new ArgumentNullException("s");
		}
		if (family == null)
		{
			throw new ArgumentNullException("family");
		}
		if (format == null)
		{
			format = XStringFormats.Default;
		}
		if (format.LineAlignment == XLineAlignment.BaseLine && layoutRect.Height != 0.0)
		{
			throw new InvalidOperationException("DrawString: With XLineAlignment.BaseLine the height of the layout rectangle must be 0.");
		}
		if (s.Length != 0)
		{
			new XFont(family.Name, emSize, style);
			DiagnosticsHelper.HandleNotImplemented("AddString: Converting a string into a graphical path is not available in CORE build.", Capabilities.Action.GlyphsToPath);
		}
	}

	public void CloseFigure()
	{
		CorePath.CloseSubpath();
	}

	public void StartFigure()
	{
	}

	public void Flatten()
	{
	}

	public void Flatten(XMatrix matrix)
	{
	}

	public void Flatten(XMatrix matrix, double flatness)
	{
	}

	public void Widen(XPen pen)
	{
	}

	public void Widen(XPen pen, XMatrix matrix)
	{
		throw new NotImplementedException("XGraphicsPath.Widen");
	}

	public void Widen(XPen pen, XMatrix matrix, double flatness)
	{
	}
}
