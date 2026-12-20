using System;
using System.IO;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace PdfSharp.Quality;

internal static class PdfFileFormatter
{
	public static void FormatDocument(string path)
	{
		try
		{
			PdfDocument pdfDocument = PdfReader.Open(path, PdfDocumentOpenMode.Modify);
			PdfObject[] allObjects = pdfDocument.Internals.GetAllObjects();
			for (int i = 0; i < allObjects.Length; i++)
			{
				if (allObjects[i] is PdfDictionary { Stream: not null } pdfDictionary)
				{
					pdfDictionary.Stream.TryUnfilter();
				}
			}
			string fileName = Path.GetFileName(path);
			path = Path.GetDirectoryName(path) ?? throw new InvalidOperationException("'" + path + "' is not a valid path.");
			fileName = Path.GetFileNameWithoutExtension(fileName) + "_.pdf";
			path = Path.Combine(path, fileName);
			pdfDocument.Save(path);
		}
		catch (Exception)
		{
		}
	}
}
