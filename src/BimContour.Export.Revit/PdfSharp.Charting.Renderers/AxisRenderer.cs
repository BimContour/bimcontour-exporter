using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal abstract class AxisRenderer : Renderer
{
	protected const double DefaultLineWidth = 0.4;

	protected const double DefaultGridLineWidth = 0.15;

	protected const double DefaultMajorTickMarkLineWidth = 1.0;

	protected const double DefaultMinorTickMarkLineWidth = 1.0;

	protected const double DefaultMajorTickMarkWidth = 4.3;

	protected const double DefaultMinorTickMarkWidth = 2.8;

	protected const double SpaceBetweenLabelAndTickmark = 2.1;

	internal AxisRenderer(RendererParameters parms)
		: base(parms)
	{
	}

	protected void InitAxisTitle(AxisRendererInfo rendererInfo, XFont defaultFont)
	{
		if (rendererInfo.Axis?._title != null)
		{
			AxisTitleRendererInfo axisTitleRendererInfo = (rendererInfo.AxisTitleRendererInfo = new AxisTitleRendererInfo());
			axisTitleRendererInfo.AxisTitle = rendererInfo.Axis._title;
			axisTitleRendererInfo.AxisTitleText = rendererInfo.Axis._title.Caption;
			axisTitleRendererInfo.AxisTitleAlignment = rendererInfo.Axis._title.Alignment;
			axisTitleRendererInfo.AxisTitleVerticalAlignment = rendererInfo.Axis._title.VerticalAlignment;
			axisTitleRendererInfo.AxisTitleFont = Converter.ToXFont(rendererInfo.Axis._title.Font, defaultFont);
			XColor color = XColors.Black;
			Font font = rendererInfo.Axis._title._font;
			if (font != null && !font.Color.IsEmpty)
			{
				color = rendererInfo.Axis._title._font.Color;
			}
			axisTitleRendererInfo.AxisTitleBrush = new XSolidBrush(color);
			axisTitleRendererInfo.AxisTitleOrientation = rendererInfo.Axis._title.Orientation;
		}
	}

	protected void InitTickLabels(AxisRendererInfo rendererInfo, XFont defaultFont)
	{
		if (rendererInfo.Axis?._tickLabels != null)
		{
			rendererInfo.TickLabelsFont = Converter.ToXFont(rendererInfo.Axis._tickLabels._font, defaultFont);
			XColor color = XColors.Black;
			Font font = rendererInfo.Axis._tickLabels._font;
			if (font != null && !font.Color.IsEmpty)
			{
				color = rendererInfo.Axis._tickLabels._font.Color;
			}
			rendererInfo.TickLabelsBrush = new XSolidBrush(color);
			rendererInfo.TickLabelsFormat = rendererInfo.Axis._tickLabels.Format;
			if (rendererInfo.TickLabelsFormat == null)
			{
				rendererInfo.TickLabelsFormat = GetDefaultTickLabelsFormat();
			}
		}
		else
		{
			rendererInfo.TickLabelsFont = defaultFont;
			rendererInfo.TickLabelsBrush = new XSolidBrush(XColors.Black);
			rendererInfo.TickLabelsFormat = GetDefaultTickLabelsFormat();
		}
	}

	protected void InitAxisLineFormat(AxisRendererInfo rendererInfo)
	{
		Axis? axis = rendererInfo.Axis;
		if (axis != null && axis._minorTickMarkInitialized)
		{
			rendererInfo.MinorTickMark = rendererInfo.Axis.MinorTickMark;
		}
		Axis? axis2 = rendererInfo.Axis;
		if (axis2 != null && axis2._majorTickMarkInitialized)
		{
			rendererInfo.MajorTickMark = rendererInfo.Axis.MajorTickMark;
		}
		else
		{
			rendererInfo.MajorTickMark = TickMarkType.Outside;
		}
		if (rendererInfo.MinorTickMark != TickMarkType.None)
		{
			rendererInfo.MinorTickMarkLineFormat = Converter.ToXPen(rendererInfo.Axis._lineFormat, XColors.Black, 1.0);
		}
		if (rendererInfo.MajorTickMark != TickMarkType.None)
		{
			rendererInfo.MajorTickMarkLineFormat = Converter.ToXPen(rendererInfo.Axis._lineFormat, XColors.Black, 1.0);
		}
		if (rendererInfo.Axis?._lineFormat != null)
		{
			rendererInfo.LineFormat = Converter.ToXPen(rendererInfo.Axis.LineFormat, XColors.Black, 0.4);
			if (!rendererInfo.Axis._majorTickMarkInitialized)
			{
				rendererInfo.MajorTickMark = TickMarkType.Outside;
			}
		}
	}

	protected void InitGridlines(AxisRendererInfo rendererInfo)
	{
		if (rendererInfo.Axis?._minorGridlines != null)
		{
			rendererInfo.MinorGridlinesLineFormat = Converter.ToXPen(rendererInfo.Axis._minorGridlines._lineFormat, XColors.Black, 0.15);
		}
		else
		{
			Axis? axis = rendererInfo.Axis;
			if (axis != null && axis.HasMinorGridlines)
			{
				rendererInfo.MinorGridlinesLineFormat = new XPen(XColors.Black, 0.15);
			}
		}
		if (rendererInfo.Axis?._majorGridlines != null)
		{
			rendererInfo.MajorGridlinesLineFormat = Converter.ToXPen(rendererInfo.Axis._majorGridlines._lineFormat, XColors.Black, 0.15);
			return;
		}
		Axis? axis2 = rendererInfo.Axis;
		if (axis2 != null && axis2.HasMajorGridlines)
		{
			rendererInfo.MajorGridlinesLineFormat = new XPen(XColors.Black, 0.15);
		}
	}

	protected abstract string GetDefaultTickLabelsFormat();
}
