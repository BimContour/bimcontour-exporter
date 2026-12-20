namespace PdfSharp.Drawing.Internal;

internal class ImagePrivateDataPng : ImagePrivateData
{
	internal readonly byte[] Bitmap;

	internal byte[]? AlphaMask;

	internal byte[]? PaletteData { get; set; }

	public ImagePrivateDataPng(byte[] bitmap, byte[]? alphaMask)
	{
		Bitmap = bitmap;
		AlphaMask = alphaMask;
	}
}
