using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace PdfSharp.Events;

internal class PageGraphicsEventArgs : PdfSharpEventArgs
{
	public PdfPage Page { get; internal set; }

	public XGraphics Graphics { get; internal set; }

	public PageGraphicsActionType ActionType { get; internal set; }

	public PageGraphicsEventArgs(PdfObject source)
		: base(source)
	{
	}
}
