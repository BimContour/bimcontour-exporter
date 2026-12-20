using System;
using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class AxisTitleRenderer : Renderer
{
	internal AxisTitleRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	internal override void Format()
	{
		XGraphics graphics = _rendererParms.Graphics;
		AxisTitleRendererInfo axisTitleRendererInfo = ((AxisRendererInfo)_rendererParms.RendererInfo).AxisTitleRendererInfo;
		if (axisTitleRendererInfo.AxisTitleText != "")
		{
			XSize xSize = graphics.MeasureString(axisTitleRendererInfo.AxisTitleText, axisTitleRendererInfo.AxisTitleFont);
			if (axisTitleRendererInfo.AxisTitleOrientation != 0.0)
			{
				XPoint[] array = new XPoint[2];
				array[0].X = 0.0;
				array[0].Y = 0.0;
				array[1].X = xSize.Width;
				array[1].Y = xSize.Height;
				XMatrix xMatrix = default;
				xMatrix.RotatePrepend(0.0 - axisTitleRendererInfo.AxisTitleOrientation);
				xMatrix.TransformPoints(array);
				xSize.Width = Math.Abs(array[1].X - array[0].X);
				xSize.Height = Math.Abs(array[1].Y - array[0].Y);
			}
			axisTitleRendererInfo.X = 0.0;
			axisTitleRendererInfo.Y = 0.0;
			axisTitleRendererInfo.Height = xSize.Height;
			axisTitleRendererInfo.Width = xSize.Width;
		}
	}

	internal override void Draw()
	{
		AxisTitleRendererInfo axisTitleRendererInfo = ((AxisRendererInfo)_rendererParms.RendererInfo).AxisTitleRendererInfo;
		if (axisTitleRendererInfo.AxisTitleText != "")
		{
			XGraphics graphics = _rendererParms.Graphics;
			if (axisTitleRendererInfo.AxisTitleOrientation != 0.0)
			{
				XRect rect = axisTitleRendererInfo.Rect;
				rect.X = 0.0 - rect.Width / 2.0;
				rect.Y = 0.0 - rect.Height / 2.0;
				double dx = axisTitleRendererInfo.AxisTitleAlignment switch
				{
					HorizontalAlignment.Center => axisTitleRendererInfo.X + axisTitleRendererInfo.Width / 2.0, 
					HorizontalAlignment.Right => axisTitleRendererInfo.X + axisTitleRendererInfo.Width - rect.Width / 2.0, 
					HorizontalAlignment.Left => axisTitleRendererInfo.X, 
					_ => axisTitleRendererInfo.X, 
				};
				double dy = axisTitleRendererInfo.AxisTitleVerticalAlignment switch
				{
					VerticalAlignment.Center => axisTitleRendererInfo.Y + axisTitleRendererInfo.Height / 2.0, 
					VerticalAlignment.Bottom => axisTitleRendererInfo.Y + axisTitleRendererInfo.Height - rect.Height / 2.0, 
					VerticalAlignment.Top => axisTitleRendererInfo.Y, 
					_ => axisTitleRendererInfo.Y, 
				};
				XStringFormat xStringFormat = new XStringFormat();
				xStringFormat.Alignment = XStringAlignment.Center;
				xStringFormat.LineAlignment = XLineAlignment.Center;
				XGraphicsState state = graphics.Save();
				graphics.TranslateTransform(dx, dy);
				graphics.RotateTransform(0.0 - axisTitleRendererInfo.AxisTitleOrientation);
				graphics.DrawString(axisTitleRendererInfo.AxisTitleText, axisTitleRendererInfo.AxisTitleFont, axisTitleRendererInfo.AxisTitleBrush, rect, xStringFormat);
				graphics.Restore(state);
			}
			else
			{
				XStringFormat xStringFormat2 = new XStringFormat();
				XStringFormat xStringFormat3 = xStringFormat2;
				xStringFormat3.Alignment = axisTitleRendererInfo.AxisTitleAlignment switch
				{
					HorizontalAlignment.Center => XStringAlignment.Center, 
					HorizontalAlignment.Right => XStringAlignment.Far, 
					HorizontalAlignment.Left => XStringAlignment.Near, 
					_ => XStringAlignment.Near, 
				};
				xStringFormat3 = xStringFormat2;
				xStringFormat3.LineAlignment = axisTitleRendererInfo.AxisTitleVerticalAlignment switch
				{
					VerticalAlignment.Center => XLineAlignment.Center, 
					VerticalAlignment.Bottom => XLineAlignment.Far, 
					VerticalAlignment.Top => XLineAlignment.Near, 
					_ => XLineAlignment.Near, 
				};
				graphics.DrawString(axisTitleRendererInfo.AxisTitleText, axisTitleRendererInfo.AxisTitleFont, axisTitleRendererInfo.AxisTitleBrush, axisTitleRendererInfo.Rect, xStringFormat2);
			}
		}
	}
}
