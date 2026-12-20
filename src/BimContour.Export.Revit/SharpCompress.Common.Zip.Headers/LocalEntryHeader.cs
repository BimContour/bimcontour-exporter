using System.IO;
using System.Linq;

namespace SharpCompress.Common.Zip.Headers;

internal class LocalEntryHeader : ZipFileEntry
{
	internal ushort Version { get; private set; }

	public LocalEntryHeader(ArchiveEncoding archiveEncoding)
		: base(ZipHeaderType.LocalEntry, archiveEncoding)
	{
	}

	internal override void Read(BinaryReader reader)
	{
		Version = reader.ReadUInt16();
		Flags = (HeaderFlags)reader.ReadUInt16();
		CompressionMethod = (ZipCompressionMethod)reader.ReadUInt16();
		LastModifiedTime = reader.ReadUInt16();
		LastModifiedDate = reader.ReadUInt16();
		Crc = reader.ReadUInt32();
		CompressedSize = reader.ReadUInt32();
		UncompressedSize = reader.ReadUInt32();
		ushort count = reader.ReadUInt16();
		ushort count2 = reader.ReadUInt16();
		byte[] bytes = reader.ReadBytes(count);
		byte[] extra = reader.ReadBytes(count2);
		if (Flags.HasFlag(HeaderFlags.Efs))
		{
			Name = ArchiveEncoding.DecodeUTF8(bytes);
		}
		else
		{
			Name = ArchiveEncoding.Decode(bytes);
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
		}
	}
}
