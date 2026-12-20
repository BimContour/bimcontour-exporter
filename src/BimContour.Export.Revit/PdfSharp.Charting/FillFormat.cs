using PdfSharp.Drawing;

namespace PdfSharp.Charting;

internal class FillFormat : DocumentObject
{
	public XColor Color { get; set; } = XColor.Empty;

	public bool Visible { get; set; }

	public FillFormat()
	{
	}

	internal FillFormat(DocumentObject parent)
		: base(parent)
	{
	}

	public new FillFormat Clone()
	{
		return (FillFormat)DeepCopy();
	}
}
