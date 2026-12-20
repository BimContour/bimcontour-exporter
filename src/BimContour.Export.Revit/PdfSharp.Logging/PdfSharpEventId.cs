namespace PdfSharp.Logging;

internal static class PdfSharpEventId
{
	public const int DocumentCreate = 50000;

	public const int PageCreate = 50001;

	public const int GraphicsCreate = 50002;

	public const int FontCreate = 50003;

	public const int PdfReaderIssue = 50010;

	internal const int Placeholder = 51234;

	private const int StartId = 50000;
}
