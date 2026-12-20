using System.Threading;
using System.Threading.Tasks;

namespace System.IO;

internal static class AbpStreamExtensions
{
	public static byte[] GetAllBytes(this Stream stream)
	{
		if (stream is MemoryStream memoryStream)
		{
			return memoryStream.ToArray();
		}
		using MemoryStream memoryStream2 = stream.CreateMemoryStream();
		return memoryStream2.ToArray();
	}

	public static async Task<byte[]> GetAllBytesAsync(this Stream stream, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (stream is MemoryStream memoryStream)
		{
			return memoryStream.ToArray();
		}
		using MemoryStream memoryStream2 = await stream.CreateMemoryStreamAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return memoryStream2.ToArray();
	}

	public static Task CopyToAsync(this Stream stream, Stream destination, CancellationToken cancellationToken)
	{
		if (stream.CanSeek)
		{
			stream.Position = 0L;
		}
		return stream.CopyToAsync(destination, 81920, cancellationToken);
	}

	public static async Task<MemoryStream> CreateMemoryStreamAsync(this Stream stream, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (stream.CanSeek)
		{
			stream.Position = 0L;
		}
		MemoryStream memoryStream = new MemoryStream();
		await CopyToAsync(stream, memoryStream, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (stream.CanSeek)
		{
			stream.Position = 0L;
		}
		memoryStream.Position = 0L;
		return memoryStream;
	}

	public static MemoryStream CreateMemoryStream(this Stream stream)
	{
		if (stream.CanSeek)
		{
			stream.Position = 0L;
		}
		MemoryStream memoryStream = new MemoryStream();
		stream.CopyTo(memoryStream);
		if (stream.CanSeek)
		{
			stream.Position = 0L;
		}
		memoryStream.Position = 0L;
		return memoryStream;
	}
}
