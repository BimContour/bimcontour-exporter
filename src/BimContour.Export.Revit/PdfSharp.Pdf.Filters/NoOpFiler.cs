using System;

namespace PdfSharp.Pdf.Filters;

internal abstract class NoOpFiler : Filter
{
	public override byte[] Encode(byte[] data)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		return (byte[])data.Clone();
	}

	public override byte[] Decode(byte[] data, FilterParms? parms)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		return (byte[])data.Clone();
	}
}
