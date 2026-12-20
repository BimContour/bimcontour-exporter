using PdfSharp.Pdf;

namespace PdfSharp.Drawing.Internal;

internal class ImageDataBitmap : ImageData
{
	public bool SegmentedColorMask;

	public int IsBitonal;

	public int K;

	public bool IsGray;

	internal readonly PdfDocumentOptions? Options;

	public byte[] Data { get; internal set; }

	public int Length { get; internal set; }

	public byte[]? DataFax { get; internal set; }

	public int LengthFax { get; internal set; }

	public byte[] AlphaMask { get; internal set; }

	public int AlphaMaskLength { get; internal set; }

	public byte[] BitmapMask { get; internal set; }

	public int BitmapMaskLength { get; internal set; }

	public byte[] PaletteData { get; set; }

	public int PaletteDataLength { get; set; }

	internal ImageDataBitmap(PdfDocumentOptions options)
	{
		Options = options;
	}

	internal ImageDataBitmap(byte[] data, byte[] mask)
	{
		Data = data;
		Length = Data.Length;
		AlphaMask = mask;
		AlphaMaskLength = AlphaMask?.Length ?? 0;
	}
}
