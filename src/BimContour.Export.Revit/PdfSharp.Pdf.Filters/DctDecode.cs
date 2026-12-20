namespace PdfSharp.Pdf.Filters;

internal class DctDecode : NoOpFiler
{
	public override byte[] Encode(byte[] data)
	{
		return base.Encode(data);
	}

	public override byte[] Decode(byte[] data, FilterParms? parms)
	{
		return base.Decode(data, parms);
	}
}
