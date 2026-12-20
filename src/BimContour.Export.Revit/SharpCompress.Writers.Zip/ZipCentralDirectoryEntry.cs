using System;
using System.Buffers.Binary;
using System.IO;
using System.Text;
using SharpCompress.Common;
using SharpCompress.Common.Zip;
using SharpCompress.Common.Zip.Headers;

namespace SharpCompress.Writers.Zip;

internal class ZipCentralDirectoryEntry
{
	private readonly ZipCompressionMethod compression;

	private readonly string fileName;

	private readonly ArchiveEncoding archiveEncoding;

	internal DateTime? ModificationTime { get; set; }

	internal string Comment { get; set; }

	internal uint Crc { get; set; }

	internal ulong Compressed { get; set; }

	internal ulong Decompressed { get; set; }

	internal ushort Zip64HeaderOffset { get; set; }

	internal ulong HeaderOffset { get; }

	public ZipCentralDirectoryEntry(ZipCompressionMethod compression, string fileName, ulong headerOffset, ArchiveEncoding archiveEncoding)
	{
		this.compression = compression;
		this.fileName = fileName;
		HeaderOffset = headerOffset;
		this.archiveEncoding = archiveEncoding;
	}

	internal uint Write(Stream outputStream)
	{
		byte[] array = archiveEncoding.Encode(fileName);
		byte[] array2 = archiveEncoding.Encode(Comment);
		bool flag = Compressed >= uint.MaxValue || Decompressed >= uint.MaxValue;
		bool flag2 = flag || HeaderOffset >= uint.MaxValue;
		ZipCompressionMethod zipCompressionMethod = compression;
		uint value = (uint)(flag2 ? uint.MaxValue : Compressed);
		uint value2 = (uint)(flag2 ? uint.MaxValue : Decompressed);
		uint value3 = (uint)(flag2 ? uint.MaxValue : HeaderOffset);
		int num = (flag2 ? 32 : 0);
		byte b = (byte)(flag2 ? 45u : 20u);
		HeaderFlags headerFlags = (object.Equals(archiveEncoding.GetEncoding(), Encoding.UTF8) ? HeaderFlags.Efs : HeaderFlags.None);
		if (!outputStream.CanSeek)
		{
			if (!flag)
			{
				headerFlags |= HeaderFlags.UsePostDataDescriptor;
			}
			if (zipCompressionMethod == ZipCompressionMethod.LZMA)
			{
				headerFlags |= HeaderFlags.Bit1;
			}
		}
		if (Decompressed == 0L && Compressed == 0L)
		{
			zipCompressionMethod = ZipCompressionMethod.None;
		}
		byte[] array3 = new byte[8] { 80, 75, 1, 2, 0, 0, 0, 0 };
		array3[4] = b;
		array3[6] = b;
		byte[] array4 = array3;
		outputStream.Write(array4, 0, 8);
		BinaryPrimitives.WriteUInt16LittleEndian(array4, (ushort)headerFlags);
		outputStream.Write(array4, 0, 2);
		BinaryPrimitives.WriteUInt16LittleEndian(array4, (ushort)zipCompressionMethod);
		outputStream.Write(array4, 0, 2);
		BinaryPrimitives.WriteUInt32LittleEndian(array4, ModificationTime.DateTimeToDosTime());
		outputStream.Write(array4, 0, 4);
		BinaryPrimitives.WriteUInt32LittleEndian(array4, Crc);
		outputStream.Write(array4, 0, 4);
		BinaryPrimitives.WriteUInt32LittleEndian(array4, value);
		outputStream.Write(array4, 0, 4);
		BinaryPrimitives.WriteUInt32LittleEndian(array4, value2);
		outputStream.Write(array4, 0, 4);
		BinaryPrimitives.WriteUInt16LittleEndian(array4, (ushort)array.Length);
		outputStream.Write(array4, 0, 2);
		BinaryPrimitives.WriteUInt16LittleEndian(array4, (ushort)num);
		outputStream.Write(array4, 0, 2);
		BinaryPrimitives.WriteUInt16LittleEndian(array4, (ushort)array2.Length);
		outputStream.Write(array4, 0, 2);
		BinaryPrimitives.WriteUInt16LittleEndian(array4, 0);
		outputStream.Write(array4, 0, 2);
		BinaryPrimitives.WriteUInt16LittleEndian(array4, (ushort)headerFlags);
		outputStream.Write(array4, 0, 2);
		BinaryPrimitives.WriteUInt16LittleEndian(array4, (ushort)headerFlags);
		outputStream.Write(array4, 0, 2);
		BinaryPrimitives.WriteUInt16LittleEndian(array4, 33024);
		outputStream.Write(array4, 0, 2);
		BinaryPrimitives.WriteUInt32LittleEndian(array4, value3);
		outputStream.Write(array4, 0, 4);
		outputStream.Write(array, 0, array.Length);
		if (flag2)
		{
			BinaryPrimitives.WriteUInt16LittleEndian(array4, 1);
			outputStream.Write(array4, 0, 2);
			BinaryPrimitives.WriteUInt16LittleEndian(array4, (ushort)(num - 4));
			outputStream.Write(array4, 0, 2);
			BinaryPrimitives.WriteUInt64LittleEndian(array4, Decompressed);
			outputStream.Write(array4, 0, 8);
			BinaryPrimitives.WriteUInt64LittleEndian(array4, Compressed);
			outputStream.Write(array4, 0, 8);
			BinaryPrimitives.WriteUInt64LittleEndian(array4, HeaderOffset);
			outputStream.Write(array4, 0, 8);
			BinaryPrimitives.WriteUInt32LittleEndian(array4, 0u);
			outputStream.Write(array4, 0, 4);
		}
		outputStream.Write(array2, 0, array2.Length);
		return (uint)(46 + array.Length + num + array2.Length);
	}
}
