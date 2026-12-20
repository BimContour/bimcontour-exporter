using System;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Threading;
using Microsoft.Extensions.Logging;

namespace Microsoft.Net.Http.Server;

internal class DisconnectListener
{
	private class ConnectionCancellation
	{
		private readonly DisconnectListener _parent;

		private volatile bool _initialized;

		private CancellationToken _cancellationToken;

		public ConnectionCancellation(DisconnectListener parent)
		{
			_parent = parent;
		}

		internal CancellationToken GetCancellationToken(ulong connectionId)
		{
			if (_initialized)
			{
				return _cancellationToken;
			}
			return InitializeCancellationToken(connectionId);
		}

		private CancellationToken InitializeCancellationToken(ulong connectionId)
		{
			object syncLock = this;
			return LazyInitializer.EnsureInitialized(ref _cancellationToken, ref _initialized, ref syncLock, () => _parent.CreateDisconnectToken(connectionId));
		}
	}

	private readonly ConcurrentDictionary<ulong, ConnectionCancellation> _connectionCancellationTokens = new ConcurrentDictionary<ulong, ConnectionCancellation>();

	private readonly RequestQueue _requestQueue;

	private readonly ILogger _logger;

	internal DisconnectListener(RequestQueue requestQueue, ILogger logger)
	{
		_requestQueue = requestQueue;
		_logger = logger;
	}

	internal CancellationToken GetTokenForConnection(ulong connectionId)
	{
		try
		{
			return GetOrCreateDisconnectToken(connectionId);
		}
		catch (Win32Exception exception)
		{
			LogHelper.LogException(_logger, "GetConnectionToken", exception);
			return CancellationToken.None;
		}
	}

	private CancellationToken GetOrCreateDisconnectToken(ulong connectionId)
	{
		if (!_connectionCancellationTokens.TryGetValue(connectionId, out var value))
		{
			value = GetCreatedConnectionCancellation(connectionId);
		}
		return value.GetCancellationToken(connectionId);
	}

	private ConnectionCancellation GetCreatedConnectionCancellation(ulong connectionId)
	{
		ConnectionCancellation value = new ConnectionCancellation(this);
		return _connectionCancellationTokens.GetOrAdd(connectionId, value);
	}

	private unsafe CancellationToken CreateDisconnectToken(ulong connectionId)
	{
		LogHelper.LogDebug(_logger, "CreateDisconnectToken", "Registering connection for disconnect for connection ID: " + connectionId);
		CancellationTokenSource cts = new CancellationTokenSource();
		CancellationToken token = cts.Token;
		SafeNativeOverlapped nativeOverlapped = null;
		ThreadPoolBoundHandle boundHandle = _requestQueue.BoundHandle;
		nativeOverlapped = new SafeNativeOverlapped(boundHandle, boundHandle.AllocateNativeOverlapped((uint errorCode, uint numBytes, NativeOverlapped* overlappedPtr) =>
		{
			LogHelper.LogDebug(_logger, "CreateDisconnectToken", "http.sys disconnect callback fired for connection ID: " + connectionId);
			nativeOverlapped.Dispose();
			_connectionCancellationTokens.TryRemove(connectionId, out var _);
			try
			{
				cts.Cancel();
			}
			catch (AggregateException exception)
			{
				LogHelper.LogException(_logger, "CreateDisconnectToken Callback", exception);
			}
		}, null, null));
		uint num;
		try
		{
			num = HttpApi.HttpWaitForDisconnectEx(_requestQueue.Handle, connectionId, 0u, nativeOverlapped);
		}
		catch (Win32Exception ex)
		{
			num = (uint)ex.NativeErrorCode;
			LogHelper.LogException(_logger, "CreateDisconnectToken", ex);
		}
		if (num != 997 && num != 0)
		{
			nativeOverlapped.Dispose();
			_connectionCancellationTokens.TryRemove(connectionId, out var _);
			LogHelper.LogDebug(_logger, "HttpWaitForDisconnectEx", new Win32Exception((int)num));
			cts.Cancel();
		}
		if (num == 0 && WebListener.SkipIOCPCallbackOnSuccess)
		{
			nativeOverlapped.Dispose();
			_connectionCancellationTokens.TryRemove(connectionId, out var _);
			cts.Cancel();
		}
		return token;
	}
}
