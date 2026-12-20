using System.IO;
using PdfSharp.Pdf.Content.Objects;

namespace PdfSharp.Pdf.Content;

internal static class ContentReader
{
	public static CSequence ReadContent(PdfPage page)
	{
		return new CParser(page).ReadContent();
	}

	public static CSequence ReadContent(byte[] content)
	{
		return new CParser(content).ReadContent();
	}

	public static CSequence ReadContent(MemoryStream content)
	{
		return new CParser(content).ReadContent();
	}
}
