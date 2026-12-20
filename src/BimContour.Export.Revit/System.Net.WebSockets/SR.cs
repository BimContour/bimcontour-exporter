namespace System.Net.WebSockets;

internal static class SR
{
	internal static readonly string net_Websockets_AlreadyOneOutstandingOperation = "net_Websockets_AlreadyOneOutstandingOperation";

	internal static readonly string net_WebSockets_Argument_InvalidMessageType = "net_WebSockets_Argument_InvalidMessageType";

	internal static readonly string net_WebSockets_InvalidCharInProtocolString = "net_WebSockets_InvalidCharInProtocolString";

	internal static readonly string net_WebSockets_InvalidCloseStatusCode = "net_WebSockets_InvalidCloseStatusCode";

	internal static readonly string net_WebSockets_InvalidCloseStatusDescription = "net_WebSockets_InvalidCloseStatusDescription";

	internal static readonly string net_WebSockets_InvalidEmptySubProtocol = "net_WebSockets_InvalidEmptySubProtocol";

	internal static readonly string net_WebSockets_InvalidState = "net_WebSockets_InvalidState";

	internal static readonly string net_WebSockets_InvalidState_ClosedOrAborted = "net_WebSockets_InvalidState_ClosedOrAborted";

	internal static readonly string net_WebSockets_ReasonNotNull = "net_WebSockets_ReasonNotNull";

	internal static readonly string net_WebSockets_UnsupportedPlatform = "net_WebSockets_UnsupportedPlatform";

	internal static string Format(string name, params object[] args)
	{
		return string.Format("TODO, RESX: {0}; ({1})", name, string.Join(",", args));
	}
}
