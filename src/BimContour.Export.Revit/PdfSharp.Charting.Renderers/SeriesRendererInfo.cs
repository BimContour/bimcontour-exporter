using System;
using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class SeriesRendererInfo : RendererInfo
{
	public Series Series;

	public DataLabelRendererInfo? DataLabelRendererInfo;

	public PointRendererInfo[] PointRendererInfos;

	public XPen LineFormat;

	public XBrush FillFormat;

	public MarkerRendererInfo MarkerRendererInfo;

	public double SumOfPoints
	{
		get
		{
			double num = 0.0;
			PointRendererInfo[] pointRendererInfos = PointRendererInfos;
			foreach (PointRendererInfo pointRendererInfo in pointRendererInfos)
			{
				if (pointRendererInfo.Point != null && !double.IsNaN(pointRendererInfo.Point.Value))
				{
					num += Math.Abs(pointRendererInfo.Point.Value);
				}
			}
			return num;
		}
	}
}
