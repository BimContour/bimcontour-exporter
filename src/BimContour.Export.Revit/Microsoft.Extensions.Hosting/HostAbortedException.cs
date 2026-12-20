using System;
using System.Runtime.Serialization;

namespace Microsoft.Extensions.Hosting;

[Serializable]
internal sealed class HostAbortedException : Exception
{
	private HostAbortedException(SerializationInfo? info, StreamingContext context)
		: base(info, context)
	{
	}

	public HostAbortedException()
		: base(_003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003ESR.HostAbortedExceptionMessage)
	{
	}

	public HostAbortedException(string? message)
		: base(message ?? _003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003ESR.HostAbortedExceptionMessage)
	{
	}

	public HostAbortedException(string? message, Exception? innerException)
		: base(message ?? _003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003ESR.HostAbortedExceptionMessage, innerException)
	{
	}
}
