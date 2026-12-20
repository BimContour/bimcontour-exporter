using PdfSharp.Diagnostics;
using PdfSharp.Pdf;

namespace PdfSharp.Drawing.Internal;

internal class ImportedImagePng : ImportedImage
{
	public ImportedImagePng(IImageImporter importer)
		: base(importer)
	{
	}

	internal override ImageData PrepareImageData(PdfDocumentOptions options)
	{
		ImagePrivateDataPng imagePrivateDataPng = ((ImagePrivateDataPng)Data) ?? NRT.ThrowOnNull<ImagePrivateDataPng>();
		ImageDataBitmap imageDataBitmap = new ImageDataBitmap(imagePrivateDataPng.Bitmap, imagePrivateDataPng.AlphaMask);
		if (imagePrivateDataPng.PaletteData != null)
		{
			imageDataBitmap.PaletteData = imagePrivateDataPng.PaletteData;
			imageDataBitmap.PaletteDataLength = imagePrivateDataPng.PaletteData.Length;
		}
		return imageDataBitmap;
	}
}
