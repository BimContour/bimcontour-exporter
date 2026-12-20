namespace PdfSharp.Drawing;

internal interface IImageImporter
{
	ImportedImage? ImportImage(StreamReaderHelper stream);

	ImageData PrepareImage(ImagePrivateData data);
}
