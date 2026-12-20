using System;
using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class ColumnDataLabelRenderer : DataLabelRenderer
{
	internal ColumnDataLabelRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	internal override void Format()
	{
		SeriesRendererInfo[] seriesRendererInfos = ((ChartRendererInfo)_rendererParms.RendererInfo).SeriesRendererInfos;
		foreach (SeriesRendererInfo seriesRendererInfo in seriesRendererInfos)
		{
			if (seriesRendererInfo.DataLabelRendererInfo == null)
			{
				continue;
			}
			XGraphics graphics = _rendererParms.Graphics;
			seriesRendererInfo.DataLabelRendererInfo.Entries = new DataLabelEntryRendererInfo[seriesRendererInfo.PointRendererInfos.Length];
			int num = 0;
			PointRendererInfo[] pointRendererInfos = seriesRendererInfo.PointRendererInfos;
			for (int j = 0; j < pointRendererInfos.Length; j++)
			{
				ColumnRendererInfo columnRendererInfo = (ColumnRendererInfo)pointRendererInfos[j];
				DataLabelEntryRendererInfo dataLabelEntryRendererInfo = new DataLabelEntryRendererInfo();
				if (seriesRendererInfo.DataLabelRendererInfo.Type != DataLabelType.None)
				{
					if (seriesRendererInfo.DataLabelRendererInfo.Type == DataLabelType.Value)
					{
						dataLabelEntryRendererInfo.Text = columnRendererInfo.Point.Value.ToString(seriesRendererInfo.DataLabelRendererInfo.Format);
					}
					else if (seriesRendererInfo.DataLabelRendererInfo.Type == DataLabelType.Percent)
					{
						throw new InvalidOperationException(PSCSR.PercentNotSupportedByColumnDataLabel);
					}
					if (dataLabelEntryRendererInfo.Text.Length > 0)
					{
						dataLabelEntryRendererInfo.Size = graphics.MeasureString(dataLabelEntryRendererInfo.Text, seriesRendererInfo.DataLabelRendererInfo.Font);
					}
				}
				seriesRendererInfo.DataLabelRendererInfo.Entries[num++] = dataLabelEntryRendererInfo;
			}
		}
		CalcPositions();
	}

	internal override void Draw()
	{
		SeriesRendererInfo[] seriesRendererInfos = ((ChartRendererInfo)_rendererParms.RendererInfo).SeriesRendererInfos;
		foreach (SeriesRendererInfo seriesRendererInfo in seriesRendererInfos)
		{
			if (seriesRendererInfo.DataLabelRendererInfo == null)
			{
				continue;
			}
			XGraphics graphics = _rendererParms.Graphics;
			XFont font = seriesRendererInfo.DataLabelRendererInfo.Font;
			XBrush fontColor = seriesRendererInfo.DataLabelRendererInfo.FontColor;
			XStringFormat center = XStringFormats.Center;
			center.LineAlignment = XLineAlignment.Center;
			DataLabelEntryRendererInfo[] entries = seriesRendererInfo.DataLabelRendererInfo.Entries;
			foreach (DataLabelEntryRendererInfo dataLabelEntryRendererInfo in entries)
			{
				if (dataLabelEntryRendererInfo.Text != null)
				{
					graphics.DrawString(dataLabelEntryRendererInfo.Text, font, fontColor, dataLabelEntryRendererInfo.Rect, center);
				}
			}
		}
	}

	internal override void CalcPositions()
	{
		SeriesRendererInfo[] seriesRendererInfos = ((ChartRendererInfo)_rendererParms.RendererInfo).SeriesRendererInfos;
		foreach (SeriesRendererInfo seriesRendererInfo in seriesRendererInfos)
		{
			if (seriesRendererInfo.DataLabelRendererInfo == null)
			{
				continue;
			}
			int num = 0;
			PointRendererInfo[] pointRendererInfos = seriesRendererInfo.PointRendererInfos;
			for (int j = 0; j < pointRendererInfos.Length; j++)
			{
				ColumnRendererInfo columnRendererInfo = (ColumnRendererInfo)pointRendererInfos[j];
				DataLabelEntryRendererInfo dataLabelEntryRendererInfo = seriesRendererInfo.DataLabelRendererInfo.Entries[num++];
				dataLabelEntryRendererInfo.X = columnRendererInfo.Rect.X + columnRendererInfo.Rect.Width / 2.0 - dataLabelEntryRendererInfo.Width / 2.0;
				switch (seriesRendererInfo.DataLabelRendererInfo.Position)
				{
				case DataLabelPosition.InsideEnd:
					dataLabelEntryRendererInfo.Y = columnRendererInfo.Rect.Y;
					if (columnRendererInfo.Point.Value < 0.0)
					{
						dataLabelEntryRendererInfo.Y = columnRendererInfo.Rect.Y + columnRendererInfo.Rect.Height - dataLabelEntryRendererInfo.Height;
					}
					break;
				case DataLabelPosition.Center:
					dataLabelEntryRendererInfo.Y = columnRendererInfo.Rect.Y + columnRendererInfo.Rect.Height / 2.0 - dataLabelEntryRendererInfo.Height / 2.0;
					break;
				case DataLabelPosition.InsideBase:
					dataLabelEntryRendererInfo.Y = columnRendererInfo.Rect.Y + columnRendererInfo.Rect.Height - dataLabelEntryRendererInfo.Height;
					if (columnRendererInfo.Point.Value < 0.0)
					{
						dataLabelEntryRendererInfo.Y = columnRendererInfo.Rect.Y;
					}
					break;
				case DataLabelPosition.OutsideEnd:
					dataLabelEntryRendererInfo.Y = columnRendererInfo.Rect.Y - dataLabelEntryRendererInfo.Height;
					if (columnRendererInfo.Point.Value < 0.0)
					{
						dataLabelEntryRendererInfo.Y = columnRendererInfo.Rect.Y + columnRendererInfo.Rect.Height;
					}
					break;
				}
			}
		}
	}
}
