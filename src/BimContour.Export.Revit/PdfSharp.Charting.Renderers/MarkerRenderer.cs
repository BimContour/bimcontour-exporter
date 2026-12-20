using System;
using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class MarkerRenderer
{
	internal static void Draw(XGraphics graphics, XPoint pos, MarkerRendererInfo rendererInfo)
	{
		if (rendererInfo.MarkerStyle == MarkerStyle.None)
		{
			return;
		}
		double point = rendererInfo.MarkerSize.Point;
		double num = point / 2.0;
		XPen pen = new XPen(rendererInfo.MarkerForegroundColor, 0.5);
		XSolidBrush brush = new XSolidBrush(rendererInfo.MarkerBackgroundColor);
		XGraphicsPath xGraphicsPath = new XGraphicsPath();
		switch (rendererInfo.MarkerStyle)
		{
		case MarkerStyle.Square:
		{
			double x2 = pos.X - num;
			double y = pos.Y - num;
			double x = pos.X + num;
			double y2 = pos.Y + num;
			xGraphicsPath.AddLine(x2, y, x, y);
			xGraphicsPath.AddLine(x, y, x, y2);
			xGraphicsPath.AddLine(x, y2, x2, y2);
			xGraphicsPath.AddLine(x2, y2, x2, y);
			break;
		}
		case MarkerStyle.Diamond:
		{
			double x;
			double y;
			xGraphicsPath.AddLine(x = pos.X + num, pos.Y, pos.X, y = pos.Y - num);
			double x2;
			xGraphicsPath.AddLine(pos.X, y, x2 = pos.X - num, pos.Y);
			double y2;
			xGraphicsPath.AddLine(x2, pos.Y, pos.X, y2 = pos.Y + num);
			xGraphicsPath.AddLine(pos.X, y2, x, pos.Y);
			break;
		}
		case MarkerStyle.Triangle:
		{
			double y = pos.Y + point / 2.0;
			double y2 = pos.Y - point / 2.0;
			double num8 = Math.Sqrt(point * point * 4.0 / 3.0) / 2.0;
			xGraphicsPath.AddLine(pos.X, y2, pos.X + num8, y);
			xGraphicsPath.AddLine(pos.X + num8, y, pos.X - num8, y);
			xGraphicsPath.AddLine(pos.X - num8, y, pos.X, y2);
			break;
		}
		case MarkerStyle.Plus:
		{
			double num8 = num / 4.0;
			xGraphicsPath.AddLine(pos.X - num, pos.Y + num8, pos.X - num8, pos.Y + num8);
			xGraphicsPath.AddLine(pos.X - num8, pos.Y + num8, pos.X - num8, pos.Y + num);
			xGraphicsPath.AddLine(pos.X - num8, pos.Y + num, pos.X + num8, pos.Y + num);
			xGraphicsPath.AddLine(pos.X + num8, pos.Y + num, pos.X + num8, pos.Y + num8);
			xGraphicsPath.AddLine(pos.X + num8, pos.Y + num8, pos.X + num, pos.Y + num8);
			xGraphicsPath.AddLine(pos.X + num, pos.Y + num8, pos.X + num, pos.Y - num8);
			xGraphicsPath.AddLine(pos.X + num, pos.Y - num8, pos.X + num8, pos.Y - num8);
			xGraphicsPath.AddLine(pos.X + num8, pos.Y - num8, pos.X + num8, pos.Y - num);
			xGraphicsPath.AddLine(pos.X + num8, pos.Y - num, pos.X - num8, pos.Y - num);
			xGraphicsPath.AddLine(pos.X - num8, pos.Y - num, pos.X - num8, pos.Y - num8);
			xGraphicsPath.AddLine(pos.X - num8, pos.Y - num8, pos.X - num, pos.Y - num8);
			xGraphicsPath.AddLine(pos.X - num, pos.Y - num8, pos.X - num, pos.Y + num8);
			break;
		}
		case MarkerStyle.Circle:
		case MarkerStyle.Dot:
		{
			double x2 = pos.X - num;
			double y = pos.Y - num;
			xGraphicsPath.AddEllipse(x2, y, point, point);
			break;
		}
		case MarkerStyle.Dash:
		{
			double x2 = pos.X - num;
			double y = pos.Y - num / 3.0;
			double x = pos.X + num;
			double y2 = pos.Y + num / 3.0;
			xGraphicsPath.AddLine(x2, y, x, y);
			xGraphicsPath.AddLine(x, y, x, y2);
			xGraphicsPath.AddLine(x, y2, x2, y2);
			xGraphicsPath.AddLine(x2, y2, x2, y);
			break;
		}
		case MarkerStyle.X:
		{
			double num8 = point / 4.0;
			xGraphicsPath.AddLine(pos.X - num + num8, pos.Y - num, pos.X, pos.Y - num8);
			xGraphicsPath.AddLine(pos.X, pos.Y - num8, pos.X + num - num8, pos.Y - num);
			xGraphicsPath.AddLine(pos.X + num - num8, pos.Y - num, pos.X + num, pos.Y - num + num8);
			xGraphicsPath.AddLine(pos.X + num, pos.Y - num + num8, pos.X + num8, pos.Y);
			xGraphicsPath.AddLine(pos.X + num8, pos.Y, pos.X + num, pos.Y + num - num8);
			xGraphicsPath.AddLine(pos.X + num, pos.Y + num - num8, pos.X + num - num8, pos.Y + num);
			xGraphicsPath.AddLine(pos.X + num - num8, pos.Y + num, pos.X, pos.Y + num8);
			xGraphicsPath.AddLine(pos.X, pos.Y + num8, pos.X - num + num8, pos.Y + num);
			xGraphicsPath.AddLine(pos.X - num + num8, pos.Y + num, pos.X - num, pos.Y + num - num8);
			xGraphicsPath.AddLine(pos.X - num, pos.Y + num - num8, pos.X - num8, pos.Y);
			xGraphicsPath.AddLine(pos.X - num8, pos.Y, pos.X - num, pos.Y - num + num8);
			break;
		}
		case MarkerStyle.Star:
		{
			XPoint[] array = new XPoint[10];
			double num2 = Math.PI * 2.0 / 5.0;
			double num3 = point / 2.0;
			double num4 = point / 5.0;
			double num5 = -Math.PI / 2.0;
			for (int i = 0; i < 10; i += 2)
			{
				array[i].X = pos.X + num3 * Math.Cos(num5);
				array[i].Y = pos.Y + num3 * Math.Sin(num5);
				num5 += num2;
			}
			num5 = -Math.PI / 4.0;
			double num6 = num4 * Math.Cos(num5);
			double num7 = num4 * Math.Sin(num5);
			array[1].X = pos.X + num6;
			array[1].Y = pos.Y + num7;
			array[9].X = pos.X - num6;
			array[9].Y = pos.Y + num7;
			num5 += num2;
			num6 = num4 * Math.Cos(num5);
			num7 = num4 * Math.Sin(num5);
			array[3].X = pos.X + num6;
			array[3].Y = pos.Y + num7;
			array[7].X = pos.X - num6;
			array[7].Y = pos.Y + num7;
			num5 += num2;
			num7 = num4 * Math.Sin(num5);
			array[5].X = pos.X;
			array[5].Y = pos.Y + num7;
			xGraphicsPath.AddLines(array);
			break;
		}
		}
		xGraphicsPath.CloseFigure();
		if (rendererInfo.MarkerStyle != MarkerStyle.Dot)
		{
			graphics.DrawPath(brush, xGraphicsPath);
			graphics.DrawPath(pen, xGraphicsPath);
		}
	}
}
