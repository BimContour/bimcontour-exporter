namespace PdfSharp.Drawing;

internal class XBitmapDecoder
{
	internal XBitmapDecoder()
	{
	}

	public static XBitmapDecoder GetPngDecoder()
	{
		return new XPngBitmapDecoder();
	}
}
