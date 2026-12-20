using System;
using System.IO;

namespace PdfSharp.Drawing;

internal class StreamReaderHelper : IDisposable
{
	public Stream OriginalStream { get; }

	internal int CurrentOffset { get; set; }

	public byte[] Data { get; }

	public int Length { get; }

	public MemoryStream? OwnedMemoryStream { get; private set; }

	internal StreamReaderHelper(byte[] data)
	{
		OriginalStream = null;
		Data = data;
		Length = data.Length;
	}

	internal StreamReaderHelper(Stream stream, int streamLength)
	{
		OriginalStream = stream;
		MemoryStream memoryStream = stream as MemoryStream;
		if (memoryStream == null)
		{
			memoryStream = (OwnedMemoryStream = ((streamLength > -1) ? new MemoryStream(streamLength) : new MemoryStream()));
			stream.CopyTo(memoryStream);
		}
		Data = memoryStream.GetBuffer();
		Length = (int)memoryStream.Length;
		if (Data.Length > Length)
		{
			byte[] array = new byte[Length];
			Buffer.BlockCopy(Data, 0, array, 0, Length);
			Data = array;
		}
	}

	internal byte GetByte(int offset)
	{
		if (CurrentOffset + offset >= Length)
		{
			return 0;
		}
		return Data[CurrentOffset + offset];
	}

	internal ushort GetWord(int offset, bool bigEndian)
	{
		return (ushort)(bigEndian ? ((GetByte(offset) << 8) + GetByte(offset + 1)) : (GetByte(offset) + (GetByte(offset + 1) << 8)));
	}

	internal uint GetDWord(int offset, bool bigEndian)
	{
		if (!bigEndian)
		{
			return (uint)(GetWord(offset, bigEndian: false) + (GetWord(offset + 2, bigEndian: false) << 16));
		}
		return (uint)((GetWord(offset, bigEndian: true) << 16) + GetWord(offset + 2, bigEndian: true));
	}

	public void Reset()
	{
		CurrentOffset = 0;
	}

	public void Dispose()
	{
		OwnedMemoryStream?.Dispose();
		OwnedMemoryStream = null;
	}
}
