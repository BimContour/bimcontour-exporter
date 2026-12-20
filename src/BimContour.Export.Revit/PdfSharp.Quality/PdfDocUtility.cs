using System;
using PdfSharp.Pdf;

namespace PdfSharp.Quality;

internal static class PdfDocUtility
{
	public static PdfDocument CreateNewPdfDocument(string? title = null)
	{
		DocTag tag = new DocTag
		{
			Title = (title ?? "")
		};
		PdfDocument pdfDocument = new PdfDocument();
		pdfDocument.Tag = tag;
		pdfDocument.Info.Title = "Created with PDFsharp";
		pdfDocument.Info.Subject = $"OS: {Environment.OSVersion}";
		pdfDocument.PageLayout = PdfPageLayout.SinglePage;
		return pdfDocument;
	}
}
