using System;
using System.Diagnostics;
using System.IO;
using PdfSharp.Pdf;

namespace PdfSharp.Quality;

internal static class PdfFileUtility
{
	public static string GetTempPdfFileName(string? namePrefix, bool addInfo = true)
	{
		return IOUtility.GetTempFileName(namePrefix, "pdf", addInfo);
	}

	public static string GetTempPdfFullFileName(string? namePrefix, bool addInfo = true)
	{
		return IOUtility.GetTempFullFileName(namePrefix, "pdf", addInfo);
	}

	public static string? FindLatestPdfTempFile(string? name, string path, bool recursive = false)
	{
		return IOUtility.FindLatestTempFile(name, path, "pdf", recursive);
	}

	public static string SaveDocument(PdfDocument doc, string name, bool addInfo = true)
	{
		string tempPdfFullFileName = GetTempPdfFullFileName(name, addInfo);
		doc.Save(tempPdfFullFileName);
		return tempPdfFullFileName;
	}

	public static string SaveAndShowDocument(PdfDocument doc, string name, bool addInfo = true)
	{
		string tempPdfFullFileName = GetTempPdfFullFileName(name, addInfo);
		doc.Save(tempPdfFullFileName);
		ShowDocument(tempPdfFullFileName);
		return tempPdfFullFileName;
	}

	public static string SaveAndShowDocumentIfDebugging(PdfDocument doc, string name, bool addInfo = true)
	{
		string tempPdfFullFileName = GetTempPdfFullFileName(name, addInfo);
		doc.Save(tempPdfFullFileName);
		ShowDocumentIfDebugging(tempPdfFullFileName);
		return tempPdfFullFileName;
	}

	public static void ShowDocument(string pdfFilename)
	{
		if (Capabilities.OperatingSystem.IsWindows)
		{
			Process.Start(new ProcessStartInfo(pdfFilename)
			{
				UseShellExecute = true
			});
			return;
		}
		if (Capabilities.OperatingSystem.IsWsl2)
		{
			CopyFile(pdfFilename);
			return;
		}
		if (Capabilities.OperatingSystem.IsLinux)
		{
			Process.Start(new ProcessStartInfo(pdfFilename));
			return;
		}
		throw new NotImplementedException("What OS?");
		static void CopyFile(string text)
		{
			try
			{
				string viewerWatchDirectory = IOUtility.GetViewerWatchDirectory();
				if (!Directory.Exists(viewerWatchDirectory))
				{
					Directory.CreateDirectory(viewerWatchDirectory);
				}
				string fileName = Path.GetFileName(text);
				string destFileName = Path.Combine(viewerWatchDirectory, fileName);
				File.Copy(text, destFileName);
			}
			catch (Exception ex)
			{
				Console.Write(ex.Message);
			}
		}
	}

	public static void ShowDocumentIfDebugging(string pdfFilename)
	{
		if (Debugger.IsAttached)
		{
			ShowDocument(pdfFilename);
		}
	}
}
