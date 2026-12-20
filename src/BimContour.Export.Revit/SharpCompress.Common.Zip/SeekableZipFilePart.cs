using System.IO;
using SharpCompress.Common.Zip.Headers;
using SharpCompress.IO;

namespace SharpCompress.Common.Zip;

internal class SeekableZipFilePart : ZipFilePart
{
	private bool _isLocalHeaderLoaded;

	private readonly SeekableZipHeaderFactory _headerFactory;

	private readonly DirectoryEntryHeader _directoryEntryHeader;

	internal string Comment => (Header as DirectoryEntryHeader).Comment;

	internal SeekableZipFilePart(SeekableZipHeaderFactory headerFactory, DirectoryEntryHeader header, Stream stream)
		: base(header, stream)
	{
		_headerFactory = headerFactory;
		_directoryEntryHeader = header;
	}

	internal override Stream GetCompressedStream()
	{
		if (!_isLocalHeaderLoaded)
		{
			LoadLocalHeader();
			_isLocalHeaderLoaded = true;
		}
		return base.GetCompressedStream();
	}

	private void LoadLocalHeader()
	{
		bool hasData = Header.HasData;
		Header = _headerFactory.GetLocalHeader(BaseStream, Header as DirectoryEntryHeader);
		Header.HasData = hasData;
	}

	protected override Stream CreateBaseStream()
	{
		BaseStream.Position = Header.DataStartPosition.Value;
		if (Header.CompressedSize == 0L && FlagUtility.HasFlag(Header.Flags, HeaderFlags.UsePostDataDescriptor))
		{
			DirectoryEntryHeader directoryEntryHeader = _directoryEntryHeader;
			if (directoryEntryHeader != null && directoryEntryHeader.HasData)
			{
				DirectoryEntryHeader directoryEntryHeader2 = _directoryEntryHeader;
				if (directoryEntryHeader2 == null || directoryEntryHeader2.CompressedSize != 0)
				{
					return new ReadOnlySubStream(BaseStream, _directoryEntryHeader.CompressedSize);
				}
			}
		}
		return BaseStream;
	}
}
