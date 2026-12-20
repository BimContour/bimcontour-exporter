namespace PdfSharp.Drawing;

internal abstract class XBitmapSource : XImage
{
	public override int PixelWidth
	{
		get
		{
			if (_importedImage != null)
			{
				return (int)_importedImage.Information.Width;
			}
			return 100;
		}
	}

	public override int PixelHeight
	{
		get
		{
			if (_importedImage != null)
			{
				return (int)_importedImage.Information.Height;
			}
			return 100;
		}
	}
}
