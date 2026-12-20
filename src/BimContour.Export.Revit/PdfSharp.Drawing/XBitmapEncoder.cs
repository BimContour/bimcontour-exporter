using System.IO;

namespace PdfSharp.Drawing;

internal abstract class XBitmapEncoder
{
	public XBitmapSource Source { get; set; }

	internal XBitmapEncoder()
	{
	}

	public static XBitmapEncoder GetPngEncoder()
	{
		return new XPngBitmapEncoder();
	}

	public abstract void Save(Stream stream);
}
