namespace PdfSharp.Drawing;

internal sealed class XBitmapImage : XBitmapSource
{
	internal XBitmapImage(int width, int height)
	{
		Initialize();
	}

	public static XBitmapSource CreateBitmap(int width, int height)
	{
		return new XBitmapImage(width, height);
	}
}
