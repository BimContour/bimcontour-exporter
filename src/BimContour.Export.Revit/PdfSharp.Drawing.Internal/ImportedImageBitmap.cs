using PdfSharp.Diagnostics;
using PdfSharp.Pdf;

namespace PdfSharp.Drawing.Internal;

internal class ImportedImageBitmap : ImportedImage
{
	public ImportedImageBitmap(IImageImporter importer, ImagePrivateDataBitmap data)
		: base(importer, data)
	{
	}

	internal override ImageData PrepareImageData(PdfDocumentOptions options)
	{
		ImagePrivateDataBitmap imagePrivateDataBitmap = ((ImagePrivateDataBitmap)Data) ?? NRT.ThrowOnNull<ImagePrivateDataBitmap>();
		ImageDataBitmap imageDataBitmap = new ImageDataBitmap(options);
		imagePrivateDataBitmap.CopyBitmap(imageDataBitmap, options);
		return imageDataBitmap;
	}
}
