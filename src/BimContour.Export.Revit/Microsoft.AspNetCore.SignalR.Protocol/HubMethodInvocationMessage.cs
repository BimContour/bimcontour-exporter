using Microsoft.AspNetCore.Shared;

namespace Microsoft.AspNetCore.SignalR.Protocol;

internal abstract class HubMethodInvocationMessage : HubInvocationMessage
{
	public string Target { get; }

	public object?[] Arguments { get; }

	public string[]? StreamIds { get; }

	protected HubMethodInvocationMessage(string? invocationId, string target, object?[] arguments, string[]? streamIds)
		: this(invocationId, target, arguments)
	{
		StreamIds = streamIds;
	}

	protected HubMethodInvocationMessage(string? invocationId, string target, object?[] arguments)
		: base(invocationId)
	{
		_003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EArgumentThrowHelper.ThrowIfNullOrEmpty(target, "target");
		Target = target;
		Arguments = arguments;
	}
}
