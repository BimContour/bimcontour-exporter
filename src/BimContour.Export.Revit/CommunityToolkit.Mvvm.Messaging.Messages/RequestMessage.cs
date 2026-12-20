using System;
using System.Diagnostics.CodeAnalysis;

namespace CommunityToolkit.Mvvm.Messaging.Messages;

internal class RequestMessage<T>
{
	private T response;

	public T Response
	{
		get
		{
			if (!HasReceivedResponse)
			{
				ThrowInvalidOperationExceptionForNoResponseReceived();
			}
			return response;
		}
	}

	public bool HasReceivedResponse { get; private set; }

	public void Reply(T response)
	{
		if (HasReceivedResponse)
		{
			ThrowInvalidOperationExceptionForDuplicateReply();
		}
		HasReceivedResponse = true;
		this.response = response;
	}

	public static implicit operator T(RequestMessage<T> message)
	{
		System.ExceptionPolyfills.ThrowIfNull(message, "message");
		return message.Response;
	}

	[_003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003EDoesNotReturn]
	private static void ThrowInvalidOperationExceptionForNoResponseReceived()
	{
		throw new InvalidOperationException("No response was received for the given request message.");
	}

	[_003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003EDoesNotReturn]
	private static void ThrowInvalidOperationExceptionForDuplicateReply()
	{
		throw new InvalidOperationException("A response has already been issued for the current message.");
	}
}
