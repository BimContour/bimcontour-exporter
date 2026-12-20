using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal abstract class DataLabelRenderer : Renderer
{
	internal DataLabelRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	internal override RendererInfo Init()
	{
		ChartRendererInfo chartRendererInfo = (ChartRendererInfo)_rendererParms.RendererInfo;
		SeriesRendererInfo[] seriesRendererInfos = chartRendererInfo.SeriesRendererInfos;
		foreach (SeriesRendererInfo seriesRendererInfo in seriesRendererInfos)
		{
			DataLabelRendererInfo dataLabelRendererInfo = new DataLabelRendererInfo();
			if (!chartRendererInfo.Chart.HasDataLabel && chartRendererInfo.Chart._dataLabel == null && !seriesRendererInfo.Series.HasDataLabel && seriesRendererInfo.Series._dataLabel == null)
			{
				continue;
			}
			DataLabel dataLabel = seriesRendererInfo.Series._dataLabel;
			if (dataLabel == null)
			{
				dataLabel = chartRendererInfo.Chart._dataLabel;
			}
			if (dataLabel == null)
			{
				dataLabelRendererInfo.Format = "0";
				dataLabelRendererInfo.Font = chartRendererInfo.DefaultDataLabelFont;
				dataLabelRendererInfo.FontColor = new XSolidBrush(XColors.Black);
				dataLabelRendererInfo.Position = DataLabelPosition.InsideEnd;
				if (chartRendererInfo.Chart._type == ChartType.Pie2D || chartRendererInfo.Chart._type == ChartType.PieExploded2D)
				{
					dataLabelRendererInfo.Type = DataLabelType.Percent;
				}
				else
				{
					dataLabelRendererInfo.Type = DataLabelType.Value;
				}
			}
			else
			{
				dataLabelRendererInfo.Format = ((dataLabel.Format.Length > 0) ? dataLabel.Format : "0");
				dataLabelRendererInfo.Font = Converter.ToXFont(dataLabel._font, chartRendererInfo.DefaultDataLabelFont);
				dataLabelRendererInfo.FontColor = Converter.ToXBrush(dataLabel._font, XColors.Black);
				if (dataLabel._positionInitialized)
				{
					dataLabelRendererInfo.Position = dataLabel._position;
				}
				else
				{
					dataLabelRendererInfo.Position = DataLabelPosition.OutsideEnd;
				}
				if (dataLabel._typeInitialized)
				{
					dataLabelRendererInfo.Type = dataLabel._type;
				}
				else if (chartRendererInfo.Chart._type == ChartType.Pie2D || chartRendererInfo.Chart._type == ChartType.PieExploded2D)
				{
					dataLabelRendererInfo.Type = DataLabelType.Percent;
				}
				else
				{
					dataLabelRendererInfo.Type = DataLabelType.Value;
				}
			}
			seriesRendererInfo.DataLabelRendererInfo = dataLabelRendererInfo;
		}
		return null;
	}

	internal abstract void CalcPositions();
}
