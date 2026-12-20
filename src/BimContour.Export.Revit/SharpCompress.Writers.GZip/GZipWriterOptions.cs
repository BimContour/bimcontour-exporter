using SharpCompress.Common;
using SharpCompress.Compressors.Deflate;

namespace SharpCompress.Writers.GZip;

internal class GZipWriterOptions : WriterOptions
{
	public CompressionLevel CompressionLevel { get; set; } = CompressionLevel.Default;

	public GZipWriterOptions()
		: base(CompressionType.GZip)
	{
	}

	internal GZipWriterOptions(WriterOptions options)
		: base(options.CompressionType)
	{
		LeaveStreamOpen = options.LeaveStreamOpen;
		ArchiveEncoding = options.ArchiveEncoding;
		if (options is GZipWriterOptions gZipWriterOptions)
		{
			CompressionLevel = gZipWriterOptions.CompressionLevel;
		}
	}
}
