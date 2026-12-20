namespace PdfSharp.Charting;

internal class AxisTitle : ChartObject
{
	internal Font? _font;

	public string Caption { get; set; } = "";

	public Font Font => _font ?? (_font = new Font(this));

	public double Orientation { get; set; }

	public HorizontalAlignment Alignment { get; set; }

	public VerticalAlignment VerticalAlignment { get; set; }

	public AxisTitle()
	{
	}

	internal AxisTitle(DocumentObject parent)
		: base(parent)
	{
	}

	public new AxisTitle Clone()
	{
		return (AxisTitle)DeepCopy();
	}

	protected override object DeepCopy()
	{
		AxisTitle axisTitle = (AxisTitle)base.DeepCopy();
		if (axisTitle._font != null)
		{
			axisTitle._font = axisTitle._font.Clone();
			axisTitle._font.Parent = axisTitle;
		}
		return axisTitle;
	}
}
