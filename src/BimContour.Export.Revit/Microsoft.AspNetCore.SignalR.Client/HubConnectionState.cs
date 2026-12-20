namespace Microsoft.AspNetCore.SignalR.Client;

internal enum HubConnectionState
{
	Disconnected,
	Connected,
	Connecting,
	Reconnecting
}
