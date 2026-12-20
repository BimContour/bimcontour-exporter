using System;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Connections;

namespace Microsoft.AspNetCore.SignalR.Protocol;

internal interface IHubProtocol
{
	string Name { get; }

	int Version { get; }

	TransferFormat TransferFormat { get; }

	bool TryParseMessage(ref ReadOnlySequence<byte> input, IInvocationBinder binder, [_003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003ENotNullWhen(true)] out HubMessage? message);

	void WriteMessage(HubMessage message, IBufferWriter<byte> output);

	ReadOnlyMemory<byte> GetMessageBytes(HubMessage message);

	bool IsVersionSupported(int version);
}
