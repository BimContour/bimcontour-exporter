using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;

namespace PdfSharp.Events;

internal class RenderTextEventArgs : PdfSharpEventArgs
{
	public bool ReevaluateGlyphIndices { get; set; }

	public XFont Font { get; set; }

	public CodePointGlyphIndexPair[] CodePointGlyphIndexPairs { get; set; }

	public RenderTextEventArgs(PdfObject source)
		: base(source)
	{
	}
}
