using System;
using System.IO;
using Microsoft.Extensions.Logging;
using PdfSharp.Drawing;
using PdfSharp.Logging;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace PdfSharp.Quality;

internal abstract class Feature : FeatureAndSnippetBase
{
	protected void RenderSnippetAsPdf(Snippet snippet)
	{
		snippet.RenderSnippetAsPdf();
		snippet.SaveAndShowFile(snippet.PdfBytes, snippet.PathName, startViewer: true);
	}

	protected void RenderSnippetAsPdf(Snippet snippet, XUnit width, XUnit height, XGraphicsUnit graphicsUnit, XPageDirection pageDirection)
	{
		snippet.RenderSnippetAsPdf(width, height, graphicsUnit, pageDirection);
		snippet.SaveAndShowFile(snippet.PdfBytes, snippet.PathName, startViewer: true);
	}

	protected virtual void RenderAllSnippets()
	{
	}

	protected PdfDocument CreateNewPdfDocument()
	{
		PdfDocument pdfDocument = new PdfDocument();
		pdfDocument.Info.Title = "Created with PDFsharp";
		pdfDocument.Info.Subject = FormattableString.Invariant($"OS: {Environment.OSVersion}");
		pdfDocument.PageLayout = PdfPageLayout.SinglePage;
		return pdfDocument;
	}

	protected string? SaveToStreamOrSaveToFile(PdfDocument document, Stream? stream, string filenameTag, bool show)
	{
		if (stream == null)
		{
			if (show)
			{
				return SaveAndShowDocument(document, filenameTag);
			}
			return SaveDocument(document, filenameTag);
		}
		document.Save(stream, closeStream: false);
		stream.Position = 0L;
		return null;
	}

	protected string SaveAndShowDocument(PdfDocument document, string filenameTag)
	{
		return PdfFileUtility.SaveAndShowDocument(document, filenameTag);
	}

	protected string SaveDocument(PdfDocument document, string filenameTag)
	{
		return PdfFileUtility.SaveDocument(document, filenameTag);
	}

	protected string ReadWritePdfDocument(string filename, PdfPasswordProvider? passwordProvider = null)
	{
		string text = Path.GetFileNameWithoutExtension(filename) + "_" + Path.GetExtension(filename);
		try
		{
			PdfDocument pdfDocument = ((passwordProvider != null) ? PdfReader.Open(filename, PdfDocumentOpenMode.Import, passwordProvider) : PdfReader.Open(filename, PdfDocumentOpenMode.Import));
			PdfDocument pdfDocument2 = new PdfDocument();
			foreach (PdfPage page in pdfDocument.Pages)
			{
				pdfDocument2.AddPage(page);
			}
			pdfDocument2.Save(text);
			return text;
		}
		catch (Exception exception)
		{
			LogHost.Logger.LogError(exception, "ReadWritePdfDocument failed with file '{filename}'.", filename);
			throw;
		}
	}
}
