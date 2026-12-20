using System;
using System.Linq;
using Autodesk.Revit.DB;

namespace BimContour.Export.Revit.Utils.ExportPdf;

internal sealed class DocumentPrintSetupScope : IDisposable
{
	private readonly TransactionGroup _group;

	private bool _disposed;

	public DocumentPrintSetupScope(Document document)
	{
		if (document == null)
		{
			throw new ArgumentNullException("document");
		}
		_group = new TransactionGroup(document, "BimContourCore PDF print setup");
		_group.Start();
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}
		_disposed = true;
		try
		{
			_group.RollBack();
		}
		catch
		{
		}
	}

	internal static PrintSetting FindNamedPrintSetting(Document document, string name)
	{
		return new FilteredElementCollector(document).OfClass(typeof(PrintSetting)).Cast<PrintSetting>().FirstOrDefault((PrintSetting ps) => string.Equals(ps.Name, name, StringComparison.OrdinalIgnoreCase));
	}
}
