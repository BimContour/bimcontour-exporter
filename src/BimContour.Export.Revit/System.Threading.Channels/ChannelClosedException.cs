namespace System.Threading.Channels;

internal class ChannelClosedException : InvalidOperationException
{
	public ChannelClosedException()
		: base(SR.ChannelClosedException_DefaultMessage)
	{
	}

	public ChannelClosedException(string? message)
		: base(message)
	{
	}

	public ChannelClosedException(Exception? innerException)
		: base(SR.ChannelClosedException_DefaultMessage, innerException)
	{
	}

	public ChannelClosedException(string? message, Exception? innerException)
		: base(message, innerException)
	{
	}
}
