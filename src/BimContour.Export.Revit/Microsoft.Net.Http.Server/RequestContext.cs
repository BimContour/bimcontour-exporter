using System;
using System.IO;
using System.Net.WebSockets;
using System.Security.Authentication.ExtendedProtection;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Primitives;

namespace Microsoft.Net.Http.Server;

internal sealed class RequestContext : IDisposable
{
	private static readonly Action<object> AbortDelegate = Abort;

	private NativeRequestContext _memoryBlob;

	private CancellationTokenSource _requestAbortSource;

	private CancellationToken? _disconnectToken;

	private bool _disposed;

	internal WebListener Server { get; }

	internal ILogger Logger => Server.Logger;

	public Request Request { get; }

	public Response Response { get; }

	public ClaimsPrincipal User => Request.User;

	public CancellationToken DisconnectToken
	{
		get
		{
			if (!_disconnectToken.HasValue)
			{
				if (_disposed || Response.BodyIsFinished)
				{
					_disconnectToken = CancellationToken.None;
				}
				else
				{
					CancellationToken tokenForConnection = Server.DisconnectListener.GetTokenForConnection(Request.UConnectionId);
					if (tokenForConnection.CanBeCanceled)
					{
						_requestAbortSource = CancellationTokenSource.CreateLinkedTokenSource(tokenForConnection);
						_disconnectToken = _requestAbortSource.Token;
					}
					else
					{
						_disconnectToken = CancellationToken.None;
					}
				}
			}
			return _disconnectToken.Value;
		}
	}

	public unsafe Guid TraceIdentifier
	{
		get
		{
			Guid result = new Guid(4291513491u, 42367, 17724, 182, 63, 132, 113, 12, 121, 103, 187);
			*(ulong*)(&result) = Request.RequestId;
			return result;
		}
	}

	public bool IsUpgradableRequest => Request.IsUpgradable;

	public bool IsWebSocketRequest
	{
		get
		{
			if (!WebSocketHelpers.AreWebSocketsSupported)
			{
				return false;
			}
			if (!IsUpgradableRequest)
			{
				return false;
			}
			if (Request.KnownMethod != HttpApi.HTTP_VERB.HttpVerbGET)
			{
				return false;
			}
			string text = Request.Headers["Connection"].ToString();
			if (text == null || text.IndexOf("Upgrade", StringComparison.OrdinalIgnoreCase) < 0)
			{
				return false;
			}
			StringValues stringValues = Request.Headers["Upgrade"];
			if (!string.Equals("websocket", stringValues, StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			StringValues stringValues2 = Request.Headers["Sec-WebSocket-Version"];
			if (!string.Equals(WebSocketHelpers.SupportedProtocolVersion, stringValues2, StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			if (!WebSocketHelpers.IsValidWebSocketKey(Request.Headers["Sec-WebSocket-Key"]))
			{
				return false;
			}
			return true;
		}
	}

	internal RequestContext(WebListener server, NativeRequestContext memoryBlob)
	{
		Server = server;
		_memoryBlob = memoryBlob;
		Request = new Request(this, _memoryBlob);
		Response = new Response(this);
	}

	public Task<Stream> UpgradeAsync()
	{
		if (!IsUpgradableRequest)
		{
			throw new InvalidOperationException("This request cannot be upgraded, it is incompatible.");
		}
		if (Response.HasStarted)
		{
			throw new InvalidOperationException("This request cannot be upgraded, the response has already started.");
		}
		Response.StatusCode = 101;
		Response.ReasonPhrase = HttpReasonPhrase.Get(HttpStatusCode.SwitchingProtocols);
		Response.SendOpaqueUpgrade();
		Request.SwitchToOpaqueMode();
		Response.SwitchToOpaqueMode();
		return Task.FromResult((Stream)new OpaqueStream(Request.Body, Response.Body));
	}

	private void ValidateWebSocketRequest()
	{
		if (!WebSocketHelpers.AreWebSocketsSupported)
		{
			throw new NotSupportedException("WebSockets are not supported on this platform.");
		}
		if (!IsUpgradableRequest)
		{
			throw new InvalidOperationException("This request is not a valid upgrade request.");
		}
		if (Request.KnownMethod != HttpApi.HTTP_VERB.HttpVerbGET)
		{
			throw new InvalidOperationException("This request is not a valid upgrade request; invalid verb: " + Request.Method);
		}
		string text = Request.Headers["Connection"].ToString();
		if (text == null || text.IndexOf("Upgrade", StringComparison.OrdinalIgnoreCase) < 0)
		{
			throw new InvalidOperationException("The Connection header is invalid: " + text);
		}
		StringValues stringValues = Request.Headers["Upgrade"];
		if (!string.Equals("websocket", stringValues, StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidOperationException("The Upgrade header is invalid: " + stringValues);
		}
		StringValues stringValues2 = Request.Headers["Sec-WebSocket-Version"];
		if (!string.Equals(WebSocketHelpers.SupportedProtocolVersion, stringValues2, StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidOperationException("The Sec-WebSocket-Version header is invalid or not supported: " + stringValues2);
		}
		if (!WebSocketHelpers.IsValidWebSocketKey(Request.Headers["Sec-WebSocket-Key"]))
		{
			throw new InvalidOperationException("The Sec-WebSocket-Key header is invalid: " + stringValues);
		}
	}

	public Task<WebSocket> AcceptWebSocketAsync()
	{
		return AcceptWebSocketAsync(null, 16384, WebSocketHelpers.DefaultKeepAliveInterval);
	}

	public Task<WebSocket> AcceptWebSocketAsync(string subProtocol)
	{
		return AcceptWebSocketAsync(subProtocol, 16384, WebSocketHelpers.DefaultKeepAliveInterval);
	}

	public Task<WebSocket> AcceptWebSocketAsync(string subProtocol, TimeSpan keepAliveInterval)
	{
		return AcceptWebSocketAsync(subProtocol, 16384, keepAliveInterval);
	}

	public Task<WebSocket> AcceptWebSocketAsync(string subProtocol, int receiveBufferSize, TimeSpan keepAliveInterval)
	{
		if (!IsUpgradableRequest)
		{
			throw new InvalidOperationException("This request cannot be upgraded.");
		}
		WebSocketHelpers.ValidateOptions(subProtocol, keepAliveInterval);
		return AcceptWebSocketAsyncCore(subProtocol, receiveBufferSize, keepAliveInterval);
	}

	private async Task<WebSocket> AcceptWebSocketAsyncCore(string subProtocol, int receiveBufferSize, TimeSpan keepAliveInterval)
	{
		ValidateWebSocketRequest();
		if (WebSocketHelpers.ProcessWebSocketProtocolHeader(Request.Headers.GetValues("Sec-WebSocket-Protocol"), subProtocol))
		{
			Response.Headers["Sec-WebSocket-Protocol"] = subProtocol;
		}
		string secWebSocketAcceptString = WebSocketHelpers.GetSecWebSocketAcceptString(Request.Headers["Sec-WebSocket-Key"]);
		Response.Headers.Append("Connection", "Upgrade");
		Response.Headers.Append("Upgrade", "websocket");
		Response.Headers.Append("Sec-WebSocket-Accept", secWebSocketAcceptString);
		return WebSocketHelpers.CreateServerWebSocket(await UpgradeAsync(), subProtocol, receiveBufferSize, keepAliveInterval);
	}

	internal bool TryGetChannelBinding(ref ChannelBinding value)
	{
		if (!Request.IsHttps)
		{
			LogHelper.LogDebug(Logger, "TryGetChannelBinding", "Channel binding requires HTTPS.");
			return false;
		}
		value = ClientCertLoader.GetChannelBindingFromTls(Server.RequestQueue, Request.UConnectionId, Logger);
		LogHelper.LogInfo(Logger, "Channel binding retrieved.");
		return value != null;
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}
		_disposed = true;
		try
		{
			_requestAbortSource?.Dispose();
			Response.Dispose();
		}
		catch
		{
			Abort();
		}
		finally
		{
			Request.Dispose();
		}
	}

	public void Abort()
	{
		_disposed = true;
		if (_requestAbortSource != null)
		{
			try
			{
				_requestAbortSource.Cancel();
			}
			catch (ObjectDisposedException)
			{
			}
			catch (Exception exception)
			{
				LogHelper.LogDebug(Logger, "Abort", exception);
			}
			_requestAbortSource.Dispose();
		}
		ForceCancelRequest();
		Request.Dispose();
		Response.Abort();
	}

	private static void Abort(object state)
	{
		((RequestContext)state).Abort();
	}

	internal CancellationTokenRegistration RegisterForCancellation(CancellationToken cancellationToken)
	{
		return cancellationToken.Register(AbortDelegate, this);
	}

	internal void ForceCancelRequest()
	{
		try
		{
			if (HttpApi.HttpCancelHttpRequest(Server.RequestQueue.Handle, Request.RequestId, IntPtr.Zero) == 1229)
			{
				Response.CancelLastWrite();
			}
		}
		catch (ObjectDisposedException)
		{
		}
	}
}
