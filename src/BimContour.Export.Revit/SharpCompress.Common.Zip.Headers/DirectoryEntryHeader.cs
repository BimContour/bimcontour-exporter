using System.IO;
using System.Linq;

namespace SharpCompress.Common.Zip.Headers;

internal class DirectoryEntryHeader : ZipFileEntry
{
	internal ushort Version { get; private set; }

	public ushort VersionNeededToExtract { get; set; }

	public long RelativeOffsetOfEntryHeader { get; set; }

	public uint ExternalFileAttributes { get; set; }

	public ushort InternalFileAttributes { get; set; }

	public ushort DiskNumberStart { get; set; }

	public string Comment { get; private set; }

	public DirectoryEntryHeader(ArchiveEncoding archiveEncoding)
		: base(ZipHeaderType.DirectoryEntry, archiveEncoding)
	{
	}

	internal override void Read(BinaryReader reader)
	{
		Version = reader.ReadUInt16();
		VersionNeededToExtract = reader.ReadUInt16();
		Flags = (HeaderFlags)reader.ReadUInt16();
		CompressionMethod = (ZipCompressionMethod)reader.ReadUInt16();
		LastModifiedTime = reader.ReadUInt16();
		LastModifiedDate = reader.ReadUInt16();
		Crc = reader.ReadUInt32();
		CompressedSize = reader.ReadUInt32();
		UncompressedSize = reader.ReadUInt32();
		ushort count = reader.ReadUInt16();
		ushort count2 = reader.ReadUInt16();
		ushort count3 = reader.ReadUInt16();
		DiskNumberStart = reader.ReadUInt16();
		InternalFileAttributes = reader.ReadUInt16();
		ExternalFileAttributes = reader.ReadUInt32();
		RelativeOffsetOfEntryHeader = reader.ReadUInt32();
		byte[] bytes = reader.ReadBytes(count);
		byte[] extra = reader.ReadBytes(count2);
		byte[] bytes2 = reader.ReadBytes(count3);
		if (Flags.HasFlag(HeaderFlags.Efs))
		{
			Name = ArchiveEncoding.DecodeUTF8(bytes);
			Comment = ArchiveEncoding.DecodeUTF8(bytes2);
		}
		else
		{
			Name = ArchiveEncoding.Decode(bytes);
			Comment = ArchiveEncoding.Decode(bytes2);
		}
		LoadExtra(extra);
		ExtraData extraData = Extra.FirstOrDefault((ExtraData u) => u.Type == ExtraDataType.UnicodePathExtraField);
		if (extraData != null)
		{
			Name = ((ExtraUnicodePathExtraField)extraData).UnicodeName;
		}
		Zip64ExtendedInformationExtraField zip64ExtendedInformationExtraField = Extra.OfType<Zip64ExtendedInformationExtraField>().FirstOrDefault();
		if (zip64ExtendedInformationExtraField != null)
		{
			if (CompressedSize == uint.MaxValue)
			{
				CompressedSize = zip64ExtendedInformationExtraField.CompressedSize;
			}
			if (UncompressedSize == uint.MaxValue)
			{
				UncompressedSize = zip64ExtendedInformationExtraField.UncompressedSize;
			}
			if (RelativeOffsetOfEntryHeader == uint.MaxValue)
			{
				RelativeOffsetOfEntryHeader = zip64ExtendedInformationExtraField.RelativeOffsetOfEntryHeader;
			}
		}
	}
}
