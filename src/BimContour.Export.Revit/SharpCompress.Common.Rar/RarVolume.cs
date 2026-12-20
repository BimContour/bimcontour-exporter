using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SharpCompress.Common.Rar.Headers;
using SharpCompress.IO;
using SharpCompress.Readers;

namespace SharpCompress.Common.Rar;

internal abstract class RarVolume : Volume
{
	private readonly RarHeaderFactory _headerFactory;

	internal ArchiveHeader ArchiveHeader { get; private set; }

	internal StreamingMode Mode => _headerFactory.StreamingMode;

	public override bool IsFirstVolume
	{
		get
		{
			EnsureArchiveHeaderLoaded();
			return ArchiveHeader.IsFirstVolume;
		}
	}

	public override bool IsMultiVolume
	{
		get
		{
			EnsureArchiveHeaderLoaded();
			return ArchiveHeader.IsVolume;
		}
	}

	public bool IsSolidArchive
	{
		get
		{
			EnsureArchiveHeaderLoaded();
			return ArchiveHeader.IsSolid;
		}
	}

	internal RarVolume(StreamingMode mode, Stream stream, ReaderOptions options)
		: base(stream, options)
	{
		_headerFactory = new RarHeaderFactory(mode, options);
	}

	internal abstract IEnumerable<RarFilePart> ReadFileParts();

	internal abstract RarFilePart CreateFilePart(MarkHeader markHeader, FileHeader fileHeader);

	internal IEnumerable<RarFilePart> GetVolumeFileParts()
	{
		MarkHeader lastMarkHeader = null;
		foreach (IRarHeader item in _headerFactory.ReadHeaders(Stream))
		{
			switch (item.HeaderType)
			{
			case HeaderType.Mark:
				lastMarkHeader = item as MarkHeader;
				break;
			case HeaderType.Archive:
				ArchiveHeader = item as ArchiveHeader;
				break;
			case HeaderType.File:
			{
				FileHeader fileHeader = item as FileHeader;
				yield return CreateFilePart(lastMarkHeader, fileHeader);
				break;
			}
			}
		}
	}

	private void EnsureArchiveHeaderLoaded()
	{
		if (ArchiveHeader == null)
		{
			if (Mode == StreamingMode.Streaming)
			{
				throw new InvalidOperationException("ArchiveHeader should never been null in a streaming read.");
			}
			GetVolumeFileParts().First();
			Stream.Position = 0L;
		}
	}
}
