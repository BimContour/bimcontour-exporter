using PdfSharp.Diagnostics;
using PdfSharp.Pdf;

namespace PdfSharp.Drawing.Internal;

internal class ImportedImageJpeg : ImportedImage
{
	public ImportedImageJpeg(IImageImporter importer, ImagePrivateDataDct data)
		: base(importer, data)
	{
	}

	internal override ImageData PrepareImageData(PdfDocumentOptions options)
	{
		ImagePrivateDataDct imagePrivateDataDct = ((ImagePrivateDataDct)Data) ?? NRT.ThrowOnNull<ImagePrivateDataDct>();
		return new ImageDataDct
		{
			Data = imagePrivateDataDct.Data,
			Length = imagePrivateDataDct.Length
		};
	}
}
