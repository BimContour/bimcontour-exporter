using System;
using PdfSharp.Pdf;

namespace PdfSharp.Drawing;

internal abstract class ImportedImage
{
	internal ImagePrivateData? Data;

	public ImageInformation Information { get; private set; } = new ImageInformation();

	protected ImportedImage(IImageImporter importer, ImagePrivateData? data)
	{
		Data = data;
		if (data != null)
		{
			data.Image = this;
		}
	}

	protected ImportedImage(IImageImporter importer)
		: this(importer, null)
	{
	}

	public ImageData ImageData(PdfDocumentOptions options)
	{
		return PrepareImageData(options);
	}

	internal virtual ImageData PrepareImageData(PdfDocumentOptions options)
	{
		throw new NotImplementedException();
	}
}
