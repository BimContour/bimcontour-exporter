using Microsoft.Extensions.Logging;

namespace PdfSharp.Logging;

internal static class PdfSharpEvent
{
	public static EventId DocumentCreate = new EventId(50000, "Document creation");

	public static EventId PageCreate = new EventId(50001, "Page creation");

	public static EventId FontCreate = new EventId(50003, "Font creation");

	public static EventId PdfReaderIssue = new EventId(50010, "PDF reader issue");

	public static EventId Placeholder = new EventId(999999, "Placeholder");
}
