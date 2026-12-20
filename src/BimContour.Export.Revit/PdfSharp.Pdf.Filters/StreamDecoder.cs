using System;
using PdfSharp.Pdf.IO;

namespace PdfSharp.Pdf.Filters;

internal static class StreamDecoder
{
	public static byte[] Decode(byte[] data, PdfDictionary decodeParms)
	{
		if (decodeParms == null)
		{
			return data;
		}
		int num = decodeParms.Elements.GetInteger("/Predictor");
		int num2 = decodeParms.Elements.GetInteger("/Colors");
		int num3 = decodeParms.Elements.GetInteger("/BitsPerComponent");
		int num4 = decodeParms.Elements.GetInteger("/Columns");
		if (num < 1)
		{
			num = 1;
		}
		if (num2 < 1)
		{
			num2 = 1;
		}
		if (num3 < 1)
		{
			num3 = 8;
		}
		if (num4 < 1)
		{
			num4 = 1;
		}
		switch (num)
		{
		case 1:
			return data;
		case 2:
			throw new NotImplementedException("TIFF predictor is not implemented");
		case 10:
		case 11:
		case 12:
		case 13:
		case 14:
		case 15:
		{
			if (num3 != 1 && num3 != 2 && num3 != 4 && num3 != 8 && num3 != 16)
			{
				throw new PdfReaderException("Invalid number of bits per component");
			}
			int num5 = (num3 * num2 * num4 + 7) / 8;
			byte[] array = new byte[data.Length / (num5 + 1) * num5];
			PngFilter.Unfilter(num5, (num3 * num2 + 7) / 8, data, array);
			return array;
		}
		default:
			throw new PdfReaderException("Invalid predictor " + num);
		}
	}
}
