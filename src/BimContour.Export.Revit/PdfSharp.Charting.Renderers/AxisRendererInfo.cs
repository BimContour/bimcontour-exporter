using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class AxisRendererInfo : AreaRendererInfo
{
	public Axis? Axis;

	public double MinimumScale;

	public double MaximumScale;

	public double MajorTick;

	public double MinorTick;

	public TickMarkType MinorTickMark;

	public TickMarkType MajorTickMark;

	public double MajorTickMarkWidth;

	public double MinorTickMarkWidth;

	public XPen MajorTickMarkLineFormat;

	public XPen MinorTickMarkLineFormat;

	public XPen? MajorGridlinesLineFormat;

	public XPen? MinorGridlinesLineFormat;

	public AxisTitleRendererInfo AxisTitleRendererInfo;

	public string? TickLabelsFormat;

	public XFont TickLabelsFont;

	public XBrush TickLabelsBrush;

	public double TickLabelsHeight;

	internal XPen? LineFormat;

	public XValues? XValues;

	public XRect InnerRect;

	public XSize LabelSize;

	public override double X
	{
		set
		{
			base.X = value;
			InnerRect.X = value;
		}
	}

	public override double Y
	{
		set
		{
			base.Y = value;
			InnerRect.Y = value + LabelSize.Height / 2.0;
		}
	}

	public override double Height
	{
		set
		{
			base.Height = value;
			InnerRect.Height = value - (InnerRect.Y - Y);
		}
	}

	public override double Width
	{
		set
		{
			base.Width = value;
			InnerRect.Width = value - LabelSize.Width / 2.0;
		}
	}
}
