using PdfSharp.Drawing;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Drawing;

internal abstract class GraphicsUnitBase : Snippet
{
	protected XFont font10ptinPP = new XFont("Arial", XUnit.FromPoint(10.0).Presentation);

	protected XFont font10pt = new XFont("Arial", 10.0);

	protected XFont font10ptInMM = new XFont("Arial", XUnit.FromPoint(10.0).Millimeter);

	protected XFont font10ptInCM = new XFont("Arial", XUnit.FromPoint(10.0).Centimeter);

	protected double CalcSizeForGraphics(double size, XGraphicsUnit graphicsUnit)
	{
		XUnit xUnit = new XUnit(size, graphicsUnit);
		xUnit.ConvertType(XGraphics.PageUnit);
		return xUnit.Value;
	}
}
