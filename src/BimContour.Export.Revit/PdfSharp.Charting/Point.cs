namespace PdfSharp.Charting;

internal class Point : ChartObject
{
	internal LineFormat? _lineFormat;

	internal FillFormat? _fillFormat;

	public LineFormat LineFormat => _lineFormat ?? (_lineFormat = new LineFormat(this));

	public FillFormat FillFormat => _fillFormat ?? (_fillFormat = new FillFormat(this));

	public double Value { get; set; }

	internal Point()
	{
	}

	public Point(double value)
		: this()
	{
		Value = value;
	}

	public new Point Clone()
	{
		return (Point)DeepCopy();
	}

	protected override object DeepCopy()
	{
		Point point = (Point)base.DeepCopy();
		if (point._lineFormat != null)
		{
			point._lineFormat = point._lineFormat.Clone();
			point._lineFormat.Parent = point;
		}
		if (point._fillFormat != null)
		{
			point._fillFormat = point._fillFormat.Clone();
			point._fillFormat.Parent = point;
		}
		return point;
	}
}
