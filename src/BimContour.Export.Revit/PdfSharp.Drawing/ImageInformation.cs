namespace PdfSharp.Drawing;

internal class ImageInformation
{
	internal enum ImageFormats
	{
		JPEG,
		JPEGGRAY,
		JPEGRGBW,
		JPEGCMYK,
		Palette1,
		Palette4,
		Palette8,
		Grayscale8,
		RGB24,
		ARGB32
	}

	internal ImageFormats ImageFormat;

	internal uint Width;

	internal uint Height;

	internal double HorizontalDPI;

	internal double VerticalDPI;

	internal double HorizontalDPM;

	internal double VerticalDPM;

	internal double HorizontalAspectRatio;

	internal double VerticalAspectRatio;

	internal uint BitCount;

	internal uint ColorsUsed;

	internal double DefaultDPI;
}
