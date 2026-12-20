using System;
using System.Collections.Generic;
using PdfSharp.Charting.Renderers;
using PdfSharp.Drawing;

namespace PdfSharp.Charting;

internal class ChartFrame
{
	private List<Chart>? _chartList;

	public XPoint Location { get; set; }

	public XSize Size { get; set; }

	public ChartFrame()
	{
	}

	public ChartFrame(XRect rect)
	{
		Location = rect.Location;
		Size = rect.Size;
	}

	public void Add(Chart chart)
	{
		if (_chartList == null)
		{
			_chartList = new List<Chart>();
		}
		_chartList.Add(chart);
	}

	public void Draw(XGraphics gfx)
	{
		gfx.DrawRoundedRectangle(XBrushes.Gainsboro, Location.X + 5.0, Location.Y + 5.0, Size.Width, Size.Height, 20.0, 20.0);
		XLinearGradientBrush brush = new XLinearGradientBrush(new XRect(Location.X, Location.Y, Size.Width, Size.Height), XColor.FromArgb(4291878639u), XColors.White, XLinearGradientMode.Vertical);
		XPen pen = new XPen(XColors.SteelBlue, 2.5);
		gfx.DrawRoundedRectangle(pen, brush, Location.X, Location.Y, Size.Width, Size.Height, 15.0, 15.0);
		if (_chartList == null)
		{
			return;
		}
		XGraphicsState state = gfx.Save();
		gfx.TranslateTransform(Location.X, Location.Y);
		int count = _chartList.Count;
		XRect boundingBox = new XRect(20.0, 20.0, Size.Width - 40.0, (Size.Height - (double)((long)(count - 1) * 30L) - 40.0) / (double)count);
		foreach (Chart chart in _chartList)
		{
			RendererParameters parms = new RendererParameters(gfx, boundingBox)
			{
				DrawingItem = chart
			};
			ChartRenderer? chartRenderer = GetChartRenderer(chart, parms) ?? throw new InvalidOperationException("No chart renderer found.");
			chartRenderer.Init();
			chartRenderer.Format();
			chartRenderer.Draw();
			boundingBox.Y += boundingBox.Height + 30.0;
		}
		gfx.Restore(state);
	}

	public void DrawChart(XGraphics gfx)
	{
		if (_chartList != null && _chartList.Count != 0)
		{
			XGraphicsState state = gfx.Save();
			gfx.TranslateTransform(Location.X, Location.Y);
			if (_chartList.Count > 0)
			{
				XRect boundingBox = new XRect(0.0, 0.0, Size.Width, Size.Height);
				Chart chart = _chartList[0];
				RendererParameters parms = new RendererParameters(gfx, boundingBox)
				{
					DrawingItem = chart
				};
				ChartRenderer? chartRenderer = GetChartRenderer(chart, parms) ?? throw new InvalidOperationException("No chart renderer found.");
				chartRenderer.Init();
				chartRenderer.Format();
				chartRenderer.Draw();
			}
			gfx.Restore(state);
		}
	}

	private ChartRenderer? GetChartRenderer(Chart chart, RendererParameters parms)
	{
		ChartType type = chart.Type;
		bool flag = false;
		if (chart._seriesCollection != null)
		{
			foreach (Series item in chart._seriesCollection)
			{
				if (item._chartType != type)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			return new CombinationChartRenderer(parms);
		}
		return type switch
		{
			ChartType.Line => (ChartRenderer?)new LineChartRenderer(parms), 
			ChartType.Column2D => new ColumnChartRenderer(parms), 
			ChartType.ColumnStacked2D => new ColumnChartRenderer(parms), 
			ChartType.Bar2D => new BarChartRenderer(parms), 
			ChartType.BarStacked2D => new BarChartRenderer(parms), 
			ChartType.Area2D => new AreaChartRenderer(parms), 
			ChartType.Pie2D => new PieChartRenderer(parms), 
			ChartType.PieExploded2D => new PieChartRenderer(parms), 
			_ => null, 
		};
	}
}
