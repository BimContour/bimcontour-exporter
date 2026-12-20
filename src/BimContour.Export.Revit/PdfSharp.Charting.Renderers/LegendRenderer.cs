using System;
using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal abstract class LegendRenderer : Renderer
{
	protected const double LeftPadding = 6.0;

	protected const double RightPadding = 6.0;

	protected const double TopPadding = 6.0;

	protected const double BottomPadding = 6.0;

	protected const double EntrySpacing = 5.0;

	protected const double DefaultLineWidth = 0.14;

	internal LegendRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	internal override void Format()
	{
		LegendRendererInfo legendRendererInfo = ((ChartRendererInfo)_rendererParms.RendererInfo).LegendRendererInfo;
		if (legendRendererInfo == null)
		{
			return;
		}
		RendererParameters rendererParameters = new RendererParameters
		{
			Graphics = _rendererParms.Graphics
		};
		bool flag = legendRendererInfo.Legend._docking == DockingType.Left || legendRendererInfo.Legend._docking == DockingType.Right;
		XSize markerArea = default;
		LegendEntryRenderer legendEntryRenderer = new LegendEntryRenderer(rendererParameters);
		LegendEntryRendererInfo[] entries = legendRendererInfo.Entries;
		for (int i = 0; i < entries.Length; i++)
		{
			LegendEntryRendererInfo legendEntryRendererInfo = (LegendEntryRendererInfo)(rendererParameters.RendererInfo = entries[i]);
			legendEntryRenderer.Format();
			markerArea.Width = Math.Max(legendEntryRendererInfo.MarkerArea.Width, markerArea.Width);
			markerArea.Height = Math.Max(legendEntryRendererInfo.MarkerArea.Height, markerArea.Height);
			if (flag)
			{
				legendRendererInfo.Width = Math.Max(legendRendererInfo.Width, legendEntryRendererInfo.Width);
				legendRendererInfo.Height += legendEntryRendererInfo.Height;
			}
			else
			{
				legendRendererInfo.Width += legendEntryRendererInfo.Width;
				legendRendererInfo.Height = Math.Max(legendRendererInfo.Height, legendEntryRendererInfo.Height);
			}
		}
		int num = 1;
		if (legendRendererInfo.BorderPen != null)
		{
			num = 2;
		}
		legendRendererInfo.Width += 12.0 * (double)num;
		legendRendererInfo.Height += 12.0 * (double)num;
		if (flag)
		{
			legendRendererInfo.Height += 5.0 * (double)(legendRendererInfo.Entries.Length - 1);
		}
		else
		{
			legendRendererInfo.Width += 5.0 * (double)(legendRendererInfo.Entries.Length - 1);
		}
		entries = legendRendererInfo.Entries;
		for (int i = 0; i < entries.Length; i++)
		{
			entries[i].MarkerArea = markerArea;
		}
	}

	internal override void Draw()
	{
		ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
		LegendRendererInfo legendRendererInfo = chartRendererInfo.LegendRendererInfo;
		if (legendRendererInfo == null)
		{
			return;
		}
		XGraphics graphics = _rendererParms.Graphics;
		RendererParameters rendererParameters = new RendererParameters();
		rendererParameters.Graphics = graphics;
		LegendEntryRenderer legendEntryRenderer = new LegendEntryRenderer(rendererParameters);
		bool flag = legendRendererInfo.Legend._docking == DockingType.Left || legendRendererInfo.Legend._docking == DockingType.Right;
		int num = 1;
		if (legendRendererInfo.BorderPen != null)
		{
			num = 2;
		}
		XRect rect = legendRendererInfo.Rect;
		rect.X += 6.0 * (double)num;
		rect.Y += 6.0 * (double)num;
		if (chartRendererInfo.LegendRendererInfo != null)
		{
			LegendEntryRendererInfo[] entries = chartRendererInfo.LegendRendererInfo.Entries;
			foreach (LegendEntryRendererInfo legendEntryRendererInfo in entries)
			{
				XRect rect2 = rect;
				rect2.Width = legendEntryRendererInfo.Width;
				rect2.Height = legendEntryRendererInfo.Height;
				legendEntryRendererInfo.Rect = rect2;
				rendererParameters.RendererInfo = legendEntryRendererInfo;
				legendEntryRenderer.Draw();
				if (flag)
				{
					rect.Y += rect2.Height + 5.0;
				}
				else
				{
					rect.X += rect2.Width + 5.0;
				}
			}
		}
		if (legendRendererInfo.BorderPen != null)
		{
			XRect rect3 = legendRendererInfo.Rect;
			rect3.X += 6.0;
			rect3.Y += 6.0;
			rect3.Width -= 12.0;
			rect3.Height -= 12.0;
			graphics.DrawRectangle(legendRendererInfo.BorderPen, rect3);
		}
	}
}
