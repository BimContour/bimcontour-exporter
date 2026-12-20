using System;
using PdfSharp.Diagnostics;
using PdfSharp.Pdf.Advanced;

namespace PdfSharp.Pdf.Filters;

internal static class Filtering
{
	private static AsciiHexDecode? _asciiHexDecode;

	private static Ascii85Decode? _ascii85Decode;

	private static LzwDecode? _lzwDecode;

	private static FlateDecode? _flateDecode;

	private static DctDecode? _dctDecode;

	public static AsciiHexDecode AsciiHexDecode => _asciiHexDecode ?? (_asciiHexDecode = new AsciiHexDecode());

	public static Ascii85Decode Ascii85Decode => _ascii85Decode ?? (_ascii85Decode = new Ascii85Decode());

	public static LzwDecode LzwDecode => _lzwDecode ?? (_lzwDecode = new LzwDecode());

	public static FlateDecode FlateDecode => _flateDecode ?? (_flateDecode = new FlateDecode());

	public static DctDecode DctDecode => _dctDecode ?? (_dctDecode = new DctDecode());

	public static Filter GetFilter(string filterName)
	{
		if (filterName.StartsWith("/", StringComparison.Ordinal))
		{
			filterName = filterName.Substring(1);
		}
		switch (filterName)
		{
		case "ASCIIHexDecode":
		case "AHx":
			return _asciiHexDecode ?? (_asciiHexDecode = new AsciiHexDecode());
		case "A85":
		case "ASCII85Decode":
			return _ascii85Decode ?? (_ascii85Decode = new Ascii85Decode());
		case "LZW":
		case "LZWDecode":
			return _lzwDecode ?? (_lzwDecode = new LzwDecode());
		case "FlateDecode":
		case "Fl":
			return _flateDecode ?? (_flateDecode = new FlateDecode());
		case "DCTDecode":
			return _dctDecode ?? (_dctDecode = new DctDecode());
		case "CCITTFaxDecode":
		case "JPXDecode":
		case "JBIG2Decode":
		case "RunLengthDecode":
		case "Crypt":
			throw new NotImplementedException("Filter not implemented: " + filterName);
		default:
			throw new NotImplementedException("Unknown filter: " + filterName);
		}
	}

	public static byte[]? Encode(byte[] data, string filterName)
	{
		return GetFilter(filterName)?.Encode(data);
	}

	public static byte[]? Encode(string rawString, string filterName)
	{
		return GetFilter(filterName)?.Encode(rawString);
	}

	public static byte[]? Decode(byte[] data, string filterName, FilterParms parms)
	{
		return GetFilter(filterName)?.Decode(data, parms);
	}

	public static byte[]? Decode(byte[] data, string filterName)
	{
		return GetFilter(filterName)?.Decode(data);
	}

	public static byte[] Decode(byte[] data, PdfItem filterItem, PdfItem? decodeParms)
	{
		byte[] array = null;
		PdfReference.Dereference(ref filterItem);
		bool flag = filterItem is PdfName;
		if (flag)
		{
			bool flag2 = ((decodeParms == null || decodeParms is PdfDictionary) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			Filter filter = GetFilter(filterItem.ToString());
			if (filter != null)
			{
				array = filter.Decode(data, new FilterParms(decodeParms as PdfDictionary));
			}
		}
		else
		{
			PdfArray pdfArray = filterItem as PdfArray;
			flag = pdfArray != null;
			if (flag)
			{
				bool flag2 = ((decodeParms == null || decodeParms is PdfArray) ? true : false);
				flag = flag2;
			}
			if (flag)
			{
				PdfArray pdfArray2 = decodeParms as PdfArray;
				if (pdfArray2 != null && pdfArray2.Elements.Count != pdfArray.Elements.Count)
				{
					return data;
				}
				for (int i = 0; i < pdfArray.Elements.Count; i++)
				{
					PdfItem filterItem2 = pdfArray.Elements[i];
					PdfItem decodeParms2 = pdfArray2?.Elements[i];
					data = Decode(data, filterItem2, decodeParms2);
				}
				array = data;
			}
		}
		return array ?? NRT.ThrowOnNull<byte[]>();
	}

	public static string DecodeToString(byte[] data, string filterName, FilterParms parms)
	{
		return GetFilter(filterName)?.DecodeToString(data, parms) ?? "";
	}

	public static string DecodeToString(byte[] data, string filterName)
	{
		return GetFilter(filterName).DecodeToString(data, null) ?? "";
	}
}
