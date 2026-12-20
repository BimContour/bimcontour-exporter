using System.IO;
using System.IO.Compression;

namespace PdfSharp.Pdf.Filters;

internal class FlateDecode : Filter
{
	public override byte[] Encode(byte[] data)
	{
		return Encode(data, PdfFlateEncodeMode.Default);
	}

	public byte[] Encode(byte[] data, PdfFlateEncodeMode mode)
	{
		using MemoryStream memoryStream = new MemoryStream();
		CompressionLevel compressionLevel = mode switch
		{
			PdfFlateEncodeMode.BestCompression => CompressionLevel.Optimal, 
			PdfFlateEncodeMode.BestSpeed => CompressionLevel.Fastest, 
			_ => CompressionLevel.Optimal, 
		};
		memoryStream.WriteByte(120);
		memoryStream.WriteByte(218);
		using DeflateStream deflateStream = new DeflateStream(memoryStream, compressionLevel, leaveOpen: true);
		deflateStream.Write(data, 0, data.Length);
		deflateStream.Close();
		memoryStream.Capacity = (int)memoryStream.Length;
		return memoryStream.GetBuffer();
	}

	public override byte[] Decode(byte[] data, FilterParms? parms)
	{
		using MemoryStream memoryStream = new MemoryStream(data);
		using MemoryStream memoryStream2 = new MemoryStream();
		_ = new byte[2]
		{
			(byte)memoryStream.ReadByte(),
			(byte)memoryStream.ReadByte()
		};
		using DeflateStream deflateStream = new DeflateStream(memoryStream, CompressionMode.Decompress, leaveOpen: true);
		deflateStream.CopyTo(memoryStream2);
		memoryStream2.Flush();
		if (memoryStream2.Length >= 0)
		{
			memoryStream2.Capacity = (int)memoryStream2.Length;
			if (parms?.DecodeParms != null)
			{
				return StreamDecoder.Decode(memoryStream2.GetBuffer(), parms.DecodeParms);
			}
		}
		return memoryStream2.GetBuffer();
	}
}
