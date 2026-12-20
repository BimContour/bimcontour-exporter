namespace System.IO;

internal static class StreamHelpers
{
	public static void ValidateCopyToArgs(Stream source, Stream destination, int bufferSize)
	{
		_003Cd263fb95_002Dbbd1_002D4f65_002Da5b1_002D3fa6f149fde0_003EExceptionPolyfills.ThrowIfNull(destination, "destination");
		if (bufferSize <= 0)
		{
			throw new ArgumentOutOfRangeException("bufferSize", bufferSize, _003Cd263fb95_002Dbbd1_002D4f65_002Da5b1_002D3fa6f149fde0_003ESR.ArgumentOutOfRange_NeedPosNum);
		}
		bool canRead = source.CanRead;
		if (!canRead && !source.CanWrite)
		{
			throw new ObjectDisposedException(null, _003Cd263fb95_002Dbbd1_002D4f65_002Da5b1_002D3fa6f149fde0_003ESR.ObjectDisposed_StreamClosed);
		}
		bool canWrite = destination.CanWrite;
		if (!canWrite && !destination.CanRead)
		{
			throw new ObjectDisposedException("destination", _003Cd263fb95_002Dbbd1_002D4f65_002Da5b1_002D3fa6f149fde0_003ESR.ObjectDisposed_StreamClosed);
		}
		if (!canRead)
		{
			throw new NotSupportedException(_003Cd263fb95_002Dbbd1_002D4f65_002Da5b1_002D3fa6f149fde0_003ESR.NotSupported_UnreadableStream);
		}
		if (!canWrite)
		{
			throw new NotSupportedException(_003Cd263fb95_002Dbbd1_002D4f65_002Da5b1_002D3fa6f149fde0_003ESR.NotSupported_UnwritableStream);
		}
	}
}
