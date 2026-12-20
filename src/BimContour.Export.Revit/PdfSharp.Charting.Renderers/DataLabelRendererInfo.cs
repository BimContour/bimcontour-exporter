using PdfSharp.Drawing;

namespace PdfSharp.Charting.Renderers;

internal class DataLabelRendererInfo : RendererInfo
{
	public DataLabelEntryRendererInfo[] Entries;

	public string Format;

	public XFont Font;

	public XBrush FontColor;

	public DataLabelPosition Position;

	public DataLabelType Type;
}
