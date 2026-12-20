using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.WebSockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace Microsoft.Net.Http.Server;

internal static class WebSocketHelpers
{
	internal static string SupportedProtocolVersion = "13";

	internal const string SecWebSocketKeyGuid = "258EAFA5-E914-47DA-95CA-C5AB0DC85B11";

	internal const string WebSocketUpgradeToken = "websocket";

	internal const int DefaultReceiveBufferSize = 16384;

	internal const int DefaultClientSendBufferSize = 16384;

	internal const int MaxControlFramePayloadLength = 123;

	internal static readonly TimeSpan DefaultKeepAliveInterval = TimeSpan.FromMinutes(2.0);

	internal const int ClientTcpCloseTimeout = 1000;

	private const int CloseStatusCodeAbort = 1006;

	private const int CloseStatusCodeFailedTLSHandshake = 1015;

	private const int InvalidCloseStatusCodesFrom = 0;

	private const int InvalidCloseStatusCodesTo = 999;

	private const string Separators = "()<>@,;:\\\"/[]?={} ";

	internal static readonly ArraySegment<byte> EmptyPayload = new ArraySegment<byte>(new byte[0], 0, 0);

	private static readonly Random KeyGenerator = new Random();

	internal static bool AreWebSocketsSupported => ComNetOS.IsWin8orLater;

	internal static bool IsValidWebSocketKey(string key)
	{
		if (string.IsNullOrWhiteSpace(key))
		{
			return false;
		}
		return true;
	}

	internal static string GetSecWebSocketAcceptString(string secWebSocketKey)
	{
		using SHA1 sHA = SHA1.Create();
		string s = secWebSocketKey + "258EAFA5-E914-47DA-95CA-C5AB0DC85B11";
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		return Convert.ToBase64String(sHA.ComputeHash(bytes));
	}

	internal static WebSocket CreateServerWebSocket(Stream opaqueStream, string subProtocol, int receiveBufferSize, TimeSpan keepAliveInterval)
	{
		return ManagedWebSocket.CreateFromConnectedStream(opaqueStream, isServer: true, subProtocol, (int)keepAliveInterval.TotalSeconds, receiveBufferSize);
	}

	internal static bool ProcessWebSocketProtocolHeader(IEnumerable<string> clientSecWebSocketProtocols, string subProtocol)
	{
		if (clientSecWebSocketProtocols == null || !clientSecWebSocketProtocols.Any())
		{
			if (!string.IsNullOrEmpty(subProtocol))
			{
				throw new WebSocketException(WebSocketError.UnsupportedProtocol, "The client did not specify a Sec-WebSocket-Protocol header. SubProtocol: " + subProtocol);
			}
			return false;
		}
		if (string.IsNullOrEmpty(subProtocol))
		{
			return false;
		}
		foreach (string clientSecWebSocketProtocol in clientSecWebSocketProtocols)
		{
			if (string.Compare(subProtocol, clientSecWebSocketProtocol, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		throw new WebSocketException(WebSocketError.UnsupportedProtocol, string.Format("Unsupported protocol: {0}; Client supported protocols: {1}", subProtocol, string.Join(", ", clientSecWebSocketProtocols)));
	}

	internal static void ValidateSubprotocol(string subProtocol)
	{
		if (string.IsNullOrEmpty(subProtocol))
		{
			return;
		}
		char[] array = subProtocol.ToCharArray();
		string text = null;
		for (int i = 0; i < array.Length; i++)
		{
			char c = array[i];
			if (c < '!' || c > '~')
			{
				text = string.Format(CultureInfo.InvariantCulture, "[{0}]", new object[1] { (int)c });
				break;
			}
			if (!char.IsLetterOrDigit(c) && "()<>@,;:\\\"/[]?={} ".IndexOf(c) >= 0)
			{
				text = c.ToString();
				break;
			}
		}
		if (text == null)
		{
			return;
		}
		throw new ArgumentException($"Invalid character '{text}' in the subProtocol '{subProtocol}'", "subProtocol");
	}

	internal static void ValidateOptions(string subProtocol, TimeSpan keepAliveInterval)
	{
		ValidateSubprotocol(subProtocol);
		if (keepAliveInterval < Timeout.InfiniteTimeSpan)
		{
			throw new ArgumentOutOfRangeException("keepAliveInterval", keepAliveInterval, "The value must be greater than or equal too 0 seconds, or -1 second to disable.");
		}
	}
}
