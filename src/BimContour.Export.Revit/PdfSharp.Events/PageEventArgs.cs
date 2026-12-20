using PdfSharp.Pdf;

namespace PdfSharp.Events;

internal class PageEventArgs : PdfSharpEventArgs
{
	public PdfPage Page { get; set; }

	public int PageIndex { get; set; }

	public PageEventType EventType { get; internal set; }

	public PageEventArgs(PdfObject source)
		: base(source)
	{
	}
}
