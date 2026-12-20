using System;
using Microsoft.Extensions.Logging;

namespace Microsoft.Net.Http.Server;

internal class UrlGroup : IDisposable
{
	private ServerSession _serverSession;

	private ILogger _logger;

	private bool _disposed;

	internal ulong Id { get; private set; }

	internal unsafe UrlGroup(ServerSession serverSession, ILogger logger)
	{
		_serverSession = serverSession;
		_logger = logger;
		ulong id = 0uL;
		uint num = HttpApi.HttpCreateUrlGroup(_serverSession.Id.DangerousGetServerSessionId(), &id, 0u);
		if (num != 0)
		{
			throw new WebListenerException((int)num);
		}
		Id = id;
	}

	internal void SetProperty(HttpApi.HTTP_SERVER_PROPERTY property, IntPtr info, uint infosize, bool throwOnError = true)
	{
		CheckDisposed();
		uint num = HttpApi.HttpSetUrlGroupProperty(Id, property, info, infosize);
		if (num != 0)
		{
			WebListenerException ex = new WebListenerException((int)num);
			LogHelper.LogException(_logger, "SetUrlGroupProperty", ex);
			if (throwOnError)
			{
				throw ex;
			}
		}
	}

	internal void RegisterPrefix(string uriPrefix, int contextId)
	{
		LogHelper.LogInfo(_logger, "Listening on prefix: " + uriPrefix);
		CheckDisposed();
		uint num = HttpApi.HttpAddUrlToUrlGroup(Id, uriPrefix, (ulong)contextId, 0u);
		switch (num)
		{
		case 183u:
			throw new WebListenerException((int)num, string.Format(Resources.Exception_PrefixAlreadyRegistered, uriPrefix));
		default:
			throw new WebListenerException((int)num);
		case 0u:
			break;
		}
	}

	internal bool UnregisterPrefix(string uriPrefix)
	{
		LogHelper.LogInfo(_logger, "Stop listening on prefix: " + uriPrefix);
		CheckDisposed();
		if (HttpApi.HttpRemoveUrlFromUrlGroup(Id, uriPrefix, 0u) == 1168)
		{
			return false;
		}
		return true;
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			uint num = HttpApi.HttpCloseUrlGroup(Id);
			if (num != 0)
			{
				LogHelper.LogError(_logger, "CleanupV2Config", "Result: " + num);
			}
			Id = 0uL;
		}
	}

	private void CheckDisposed()
	{
		if (_disposed)
		{
			throw new ObjectDisposedException(GetType().FullName);
		}
	}
}
