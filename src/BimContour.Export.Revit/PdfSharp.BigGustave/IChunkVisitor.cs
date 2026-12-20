using System.IO;

namespace PdfSharp.BigGustave;

internal interface IChunkVisitor
{
	void Visit(Stream stream, ImageHeader header, ChunkHeader chunkHeader, byte[] data, byte[] crc);
}
