using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace CommunityToolkit.Mvvm.Messaging.Messages;

internal class AsyncRequestMessage<T>
{
	private Task<T>? response;

	public Task<T> Response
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
		Reply(Task.FromResult(response));
	}

	public void Reply(Task<T> response)
	{
		System.ExceptionPolyfills.ThrowIfNull(response, "response");
		if (HasReceivedResponse)
		{
			ThrowInvalidOperationExceptionForDuplicateReply();
		}
		HasReceivedResponse = true;
		this.response = response;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public TaskAwaiter<T> GetAwaiter()
	{
		return Response.GetAwaiter();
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
