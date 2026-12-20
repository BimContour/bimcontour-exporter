using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using SharpCompress.Common.Tar.Headers;
using SharpCompress.Compressors;
using SharpCompress.Compressors.Deflate;

namespace SharpCompress.Common.GZip;

internal class GZipFilePart : FilePart
{
	private string _name;

	private readonly Stream _stream;

	internal long EntryStartPosition { get; }

	internal DateTime? DateModified { get; private set; }

	internal override string FilePartName => _name;

	internal GZipFilePart(Stream stream, ArchiveEncoding archiveEncoding)
		: base(archiveEncoding)
	{
		ReadAndValidateGzipHeader(stream);
		EntryStartPosition = stream.Position;
		_stream = stream;
	}

	internal override Stream GetCompressedStream()
	{
		return new DeflateStream(_stream, CompressionMode.Decompress);
	}

	internal override Stream GetRawStream()
	{
		return _stream;
	}

	private void ReadAndValidateGzipHeader(Stream stream)
	{
		byte[] array = new byte[10];
		switch (stream.Read(array, 0, array.Length))
		{
		case 0:
			break;
		default:
			throw new ZlibException("Not a valid GZIP stream.");
		case 10:
		{
			if (array[0] != 31 || array[1] != 139 || array[2] != 8)
			{
				throw new ZlibException("Bad GZIP header.");
			}
			int num = BinaryPrimitives.ReadInt32LittleEndian(MemoryExtensions.AsSpan(array, 4));
			DateModified = TarHeader.EPOCH.AddSeconds(num);
			if ((array[3] & 4) == 4)
			{
				int num2 = stream.Read(array, 0, 2);
				short num3 = (short)(array[0] + array[1] * 256);
				byte[] buffer = new byte[num3];
				if (!stream.ReadFully(buffer))
				{
					throw new ZlibException("Unexpected end-of-file reading GZIP header.");
				}
				num2 = num3;
			}
			if ((array[3] & 8) == 8)
			{
				_name = ReadZeroTerminatedString(stream);
			}
			if ((array[3] & 0x10) == 16)
			{
				ReadZeroTerminatedString(stream);
			}
			if ((array[3] & 2) == 2)
			{
				stream.ReadByte();
			}
			break;
		}
		}
	}

	private string ReadZeroTerminatedString(Stream stream)
	{
		byte[] array = new byte[1];
		List<byte> list = new List<byte>();
		bool flag = false;
		do
		{
			if (stream.Read(array, 0, 1) != 1)
			{
				throw new ZlibException("Unexpected EOF reading GZIP header.");
			}
			if (array[0] == 0)
			{
				flag = true;
			}
			else
			{
				list.Add(array[0]);
			}
		}
		while (!flag);
		byte[] bytes = list.ToArray();
		return ArchiveEncoding.Decode(bytes);
	}
}
