using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class BarClusteredLegendRenderer : ColumnLikeLegendRenderer
{
	internal BarClusteredLegendRenderer(RendererParameters parms)
		: base(parms)
	{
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
		RendererParameters rendererParameters = new RendererParameters
		{
			Graphics = graphics
		};
		LegendEntryRenderer legendEntryRenderer = new LegendEntryRenderer(rendererParameters);
		bool flag = legendRendererInfo.Legend._docking == DockingType.Left || legendRendererInfo.Legend._docking == DockingType.Right;
		int num = 1;
		if (legendRendererInfo.BorderPen != null)
		{
			num = 2;
		}
		XRect rect = legendRendererInfo.Rect;
		rect.X += 6.0 * (double)num;
		if (flag)
		{
			rect.Y = rect.Bottom - 6.0 * (double)num;
		}
		else
		{
			rect.Y += 6.0 * (double)num;
		}
		if (chartRendererInfo.LegendRendererInfo != null)
		{
			LegendEntryRendererInfo[] entries = chartRendererInfo.LegendRendererInfo.Entries;
			foreach (LegendEntryRendererInfo legendEntryRendererInfo in entries)
			{
				if (flag)
				{
					rect.Y -= legendEntryRendererInfo.Height;
				}
				XRect rect2 = rect;
				rect2.Width = legendEntryRendererInfo.Width;
				rect2.Height = legendEntryRendererInfo.Height;
				legendEntryRendererInfo.Rect = rect2;
				rendererParameters.RendererInfo = legendEntryRendererInfo;
				legendEntryRenderer.Draw();
				if (flag)
				{
					rect.Y -= 5.0;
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
