namespace PdfSharp.Drawing.Internal;

internal class ImagePrivateDataDct : ImagePrivateData
{
	public byte[] Data { get; }

	public int Length { get; }

	public ImagePrivateDataDct(byte[] data, int length)
	{
		Data = data;
		Length = length;
	}
}
