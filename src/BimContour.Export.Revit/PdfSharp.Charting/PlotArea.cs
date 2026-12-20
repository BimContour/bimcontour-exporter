using PdfSharp.Drawing;

namespace PdfSharp.Charting;

internal class PlotArea : ChartObject
{
	internal LineFormat? _lineFormat;

	internal FillFormat? _fillFormat;

	public LineFormat LineFormat => _lineFormat ?? (_lineFormat = new LineFormat(this));

	public FillFormat FillFormat => _fillFormat ?? (_fillFormat = new FillFormat(this));

	public XUnit LeftPadding { get; set; }

	public XUnit RightPadding { get; set; }

	public XUnit TopPadding { get; set; }

	public XUnit BottomPadding { get; set; }

	internal PlotArea()
	{
	}

	internal PlotArea(DocumentObject parent)
		: base(parent)
	{
	}

	public new PlotArea Clone()
	{
		return (PlotArea)DeepCopy();
	}

	protected override object DeepCopy()
	{
		PlotArea plotArea = (PlotArea)base.DeepCopy();
		if (plotArea._lineFormat != null)
		{
			plotArea._lineFormat = plotArea._lineFormat.Clone();
			plotArea._lineFormat.Parent = plotArea;
		}
		if (plotArea._fillFormat != null)
		{
			plotArea._fillFormat = plotArea._fillFormat.Clone();
			plotArea._fillFormat.Parent = plotArea;
		}
		return plotArea;
	}
}
