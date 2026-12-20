namespace PdfSharp.Charting;

internal class Gridlines : ChartObject
{
	internal LineFormat? _lineFormat;

	public LineFormat LineFormat => _lineFormat ?? (_lineFormat = new LineFormat(this));

	public Gridlines()
	{
	}

	internal Gridlines(DocumentObject parent)
		: base(parent)
	{
	}

	public new Gridlines Clone()
	{
		return (Gridlines)DeepCopy();
	}

	protected override object DeepCopy()
	{
		Gridlines gridlines = (Gridlines)base.DeepCopy();
		if (gridlines._lineFormat != null)
		{
			gridlines._lineFormat = gridlines._lineFormat.Clone();
			gridlines._lineFormat.Parent = gridlines;
		}
		return gridlines;
	}
}
