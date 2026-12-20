namespace BimContour.Export.Revit.Models.ExportPdf;

public class SheetPaperFormat
{
	public string PrintFormatName { get; }

	public bool Landscape { get; }

	public double WidthMm { get; }

	public double HeightMm { get; }

	public SheetPaperFormat(string printFormatName, bool landscape, double widthMm, double heightMm)
	{
		PrintFormatName = printFormatName;
		Landscape = landscape;
		WidthMm = widthMm;
		HeightMm = heightMm;
	}
}
