namespace PdfSharp.Charting;

internal class TickLabels : ChartObject
{
	internal Font? _font;

	public string Format { get; set; } = "";

	public Font Font => _font ?? (_font = new Font(this));

	public TickLabels()
	{
	}

	internal TickLabels(DocumentObject parent)
		: base(parent)
	{
	}

	public new TickLabels Clone()
	{
		return (TickLabels)DeepCopy();
	}

	protected override object DeepCopy()
	{
		TickLabels tickLabels = (TickLabels)base.DeepCopy();
		if (tickLabels._font != null)
		{
			tickLabels._font = tickLabels._font.Clone();
			tickLabels._font.Parent = tickLabels;
		}
		return tickLabels;
	}
}
