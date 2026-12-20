using System;
using System.Buffers.Binary;

namespace SharpCompress.Common.Zip.Headers;

internal class Zip64ExtendedInformationExtraField : ExtraData
{
	public long UncompressedSize { get; private set; }

	public long CompressedSize { get; private set; }

	public long RelativeOffsetOfEntryHeader { get; private set; }

	public uint VolumeNumber { get; private set; }

	public Zip64ExtendedInformationExtraField(ExtraDataType type, ushort length, byte[] dataBytes)
	{
		Type = type;
		Length = length;
		DataBytes = dataBytes;
		Process();
	}

	private void Process()
	{
		switch (DataBytes.Length)
		{
		case 4:
			VolumeNumber = BinaryPrimitives.ReadUInt32LittleEndian(DataBytes);
			break;
		case 8:
			RelativeOffsetOfEntryHeader = BinaryPrimitives.ReadInt64LittleEndian(DataBytes);
			break;
		case 12:
			RelativeOffsetOfEntryHeader = BinaryPrimitives.ReadInt64LittleEndian(DataBytes);
			VolumeNumber = BinaryPrimitives.ReadUInt32LittleEndian(MemoryExtensions.AsSpan(DataBytes, 8));
			break;
		case 16:
			UncompressedSize = BinaryPrimitives.ReadInt64LittleEndian(DataBytes);
			CompressedSize = BinaryPrimitives.ReadInt64LittleEndian(MemoryExtensions.AsSpan(DataBytes, 8));
			break;
		case 20:
			UncompressedSize = BinaryPrimitives.ReadInt64LittleEndian(DataBytes);
			CompressedSize = BinaryPrimitives.ReadInt64LittleEndian(MemoryExtensions.AsSpan(DataBytes, 8));
			VolumeNumber = BinaryPrimitives.ReadUInt32LittleEndian(MemoryExtensions.AsSpan(DataBytes, 16));
			break;
		case 24:
			UncompressedSize = BinaryPrimitives.ReadInt64LittleEndian(DataBytes);
			CompressedSize = BinaryPrimitives.ReadInt64LittleEndian(MemoryExtensions.AsSpan(DataBytes, 8));
			RelativeOffsetOfEntryHeader = BinaryPrimitives.ReadInt64LittleEndian(MemoryExtensions.AsSpan(DataBytes, 16));
			break;
		case 28:
			UncompressedSize = BinaryPrimitives.ReadInt64LittleEndian(DataBytes);
			CompressedSize = BinaryPrimitives.ReadInt64LittleEndian(MemoryExtensions.AsSpan(DataBytes, 8));
			RelativeOffsetOfEntryHeader = BinaryPrimitives.ReadInt64LittleEndian(MemoryExtensions.AsSpan(DataBytes, 16));
			VolumeNumber = BinaryPrimitives.ReadUInt32LittleEndian(MemoryExtensions.AsSpan(DataBytes, 24));
			break;
		default:
			throw new ArchiveException("Unexpected size of of Zip64 extended information extra field");
		}
	}
}
