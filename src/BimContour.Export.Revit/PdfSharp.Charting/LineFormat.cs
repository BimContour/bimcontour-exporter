using PdfSharp.Drawing;

namespace PdfSharp.Charting;

internal class LineFormat : DocumentObject
{
	public bool Visible { get; set; }

	public XUnit Width { get; set; }

	public XColor Color { get; set; } = XColor.Empty;

	public XDashStyle DashStyle { get; set; }

	public LineStyle Style { get; set; }

	public LineFormat()
	{
	}

	internal LineFormat(DocumentObject parent)
		: base(parent)
	{
	}

	public new LineFormat Clone()
	{
		return (LineFormat)DeepCopy();
	}
}
