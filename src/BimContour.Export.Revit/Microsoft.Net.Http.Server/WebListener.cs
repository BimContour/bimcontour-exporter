using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Microsoft.Net.Http.Server;

internal sealed class WebListener : IDisposable
{
	internal enum State
	{
		Stopped,
		Started,
		Disposed
	}

	internal static readonly bool SkipIOCPCallbackOnSuccess = ComNetOS.IsWin8orLater;

	private const int UnknownHeaderLimit = 1000;

	private volatile State _state;

	private ServerSession _serverSession;

	private UrlGroup _urlGroup;

	private RequestQueue _requestQueue;

	private DisconnectListener _disconnectListener;

	private object _internalLock;

	internal ILogger Logger => Settings.Logger;

	internal UrlGroup UrlGroup => _urlGroup;

	internal RequestQueue RequestQueue => _requestQueue;

	internal DisconnectListener DisconnectListener => _disconnectListener;

	public WebListenerSettings Settings { get; }

	public bool IsListening => _state == State.Started;

	public WebListener()
		: this(new WebListenerSettings())
	{
	}

	public WebListener(WebListenerSettings settings)
	{
		if (settings == null)
		{
			throw new ArgumentNullException("settings");
		}
		if (!HttpApi.Supported)
		{
			throw new PlatformNotSupportedException();
		}
		Settings = settings;
		_state = State.Stopped;
		_internalLock = new object();
		try
		{
			_serverSession = new ServerSession();
			_urlGroup = new UrlGroup(_serverSession, Logger);
			_requestQueue = new RequestQueue(_urlGroup, Logger);
			_disconnectListener = new DisconnectListener(_requestQueue, Logger);
		}
		catch (Exception exception)
		{
			_requestQueue?.Dispose();
			_urlGroup?.Dispose();
			_serverSession?.Dispose();
			LogHelper.LogException(Logger, ".Ctor", exception);
			throw;
		}
	}

	public void Start()
	{
		CheckDisposed();
		LogHelper.LogInfo(Logger, "Start");
		lock (_internalLock)
		{
			try
			{
				CheckDisposed();
				if (_state != State.Started)
				{
					Settings.Authentication.SetUrlGroupSecurity(UrlGroup);
					Settings.Timeouts.SetUrlGroupTimeouts(UrlGroup);
					Settings.SetRequestQueueLimit(RequestQueue);
					_requestQueue.AttachToUrlGroup();
					try
					{
						Settings.UrlPrefixes.RegisterAllPrefixes(UrlGroup);
					}
					catch (WebListenerException)
					{
						_requestQueue.DetachFromUrlGroup();
						throw;
					}
					_state = State.Started;
				}
			}
			catch (Exception exception)
			{
				_state = State.Disposed;
				DisposeInternal();
				LogHelper.LogException(Logger, "Start", exception);
				throw;
			}
		}
	}

	private void Stop()
	{
		try
		{
			lock (_internalLock)
			{
				CheckDisposed();
				if (_state != State.Stopped)
				{
					Settings.UrlPrefixes.UnregisterAllPrefixes();
					_state = State.Stopped;
					_requestQueue.DetachFromUrlGroup();
				}
			}
		}
		catch (Exception exception)
		{
			LogHelper.LogException(Logger, "Stop", exception);
			throw;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	private void Dispose(bool disposing)
	{
		if (!disposing)
		{
			return;
		}
		lock (_internalLock)
		{
			try
			{
				if (_state != State.Disposed)
				{
					LogHelper.LogInfo(Logger, "Dispose");
					Stop();
					DisposeInternal();
				}
			}
			catch (Exception exception)
			{
				LogHelper.LogException(Logger, "Dispose", exception);
				throw;
			}
			finally
			{
				_state = State.Disposed;
			}
		}
	}

	private void DisposeInternal()
	{
		_requestQueue.Dispose();
		_urlGroup.Dispose();
		_serverSession.Dispose();
	}

	public Task<RequestContext> AcceptAsync()
	{
		AsyncAcceptContext asyncAcceptContext = null;
		try
		{
			CheckDisposed();
			asyncAcceptContext = new AsyncAcceptContext(this);
			uint num = asyncAcceptContext.QueueBeginGetContext();
			if (num != 0 && num != 997)
			{
				asyncAcceptContext.Dispose();
				throw new WebListenerException((int)num);
			}
		}
		catch (Exception exception)
		{
			LogHelper.LogException(Logger, "GetContextAsync", exception);
			throw;
		}
		return asyncAcceptContext.Task;
	}

	internal bool ValidateRequest(NativeRequestContext requestMemory)
	{
		if (requestMemory.UnknownHeaderCount > 1000)
		{
			SendError(requestMemory.RequestId, HttpStatusCode.BadRequest);
			return false;
		}
		return true;
	}

	internal bool ValidateAuth(NativeRequestContext requestMemory)
	{
		if (!Settings.Authentication.AllowAnonymous && !requestMemory.CheckAuthenticated())
		{
			SendError(requestMemory.RequestId, HttpStatusCode.Unauthorized, AuthenticationManager.GenerateChallenges(Settings.Authentication.Schemes));
			return false;
		}
		return true;
	}

	internal unsafe void SendError(ulong requestId, HttpStatusCode httpStatusCode, IList<string> authChallenges = null)
	{
		HttpApi.HTTP_RESPONSE_V2 hTTP_RESPONSE_V = default;
		hTTP_RESPONSE_V.Response_V1.Version = default;
		hTTP_RESPONSE_V.Response_V1.Version.MajorVersion = 1;
		hTTP_RESPONSE_V.Response_V1.Version.MinorVersion = 1;
		List<GCHandle> list = null;
		try
		{
			if (authChallenges != null && authChallenges.Count > 0)
			{
				list = new List<GCHandle>();
				HttpApi.HTTP_RESPONSE_INFO[] array = null;
				array = new HttpApi.HTTP_RESPONSE_INFO[1];
				GCHandle item = GCHandle.Alloc(array, GCHandleType.Pinned);
				list.Add(item);
				hTTP_RESPONSE_V.pResponseInfo = (HttpApi.HTTP_RESPONSE_INFO*)(void*)item.AddrOfPinnedObject();
				array[hTTP_RESPONSE_V.ResponseInfoCount].Type = HttpApi.HTTP_RESPONSE_INFO_TYPE.HttpResponseInfoTypeMultipleKnownHeaders;
				array[hTTP_RESPONSE_V.ResponseInfoCount].Length = (uint)Marshal.SizeOf<HttpApi.HTTP_MULTIPLE_KNOWN_HEADERS>();
				HttpApi.HTTP_MULTIPLE_KNOWN_HEADERS hTTP_MULTIPLE_KNOWN_HEADERS = new HttpApi.HTTP_MULTIPLE_KNOWN_HEADERS
				{
					HeaderId = HttpApi.HTTP_RESPONSE_HEADER_ID.Enum.HttpHeaderWwwAuthenticate,
					Flags = HttpApi.HTTP_RESPONSE_INFO_FLAGS.PreserveOrder
				};
				HttpApi.HTTP_KNOWN_HEADER[] array2 = new HttpApi.HTTP_KNOWN_HEADER[authChallenges.Count];
				item = GCHandle.Alloc(array2, GCHandleType.Pinned);
				list.Add(item);
				hTTP_MULTIPLE_KNOWN_HEADERS.KnownHeaders = (HttpApi.HTTP_KNOWN_HEADER*)(void*)item.AddrOfPinnedObject();
				for (int i = 0; i < authChallenges.Count; i++)
				{
					byte[] bytes = HeaderEncoding.GetBytes(authChallenges[i]);
					array2[hTTP_MULTIPLE_KNOWN_HEADERS.KnownHeaderCount].RawValueLength = (ushort)bytes.Length;
					item = GCHandle.Alloc(bytes, GCHandleType.Pinned);
					list.Add(item);
					array2[hTTP_MULTIPLE_KNOWN_HEADERS.KnownHeaderCount].pRawValue = (sbyte*)(void*)item.AddrOfPinnedObject();
					hTTP_MULTIPLE_KNOWN_HEADERS.KnownHeaderCount++;
				}
				item = GCHandle.Alloc(hTTP_MULTIPLE_KNOWN_HEADERS, GCHandleType.Pinned);
				list.Add(item);
				array[0].pInfo = (HttpApi.HTTP_MULTIPLE_KNOWN_HEADERS*)(void*)item.AddrOfPinnedObject();
				hTTP_RESPONSE_V.ResponseInfoCount = 1;
			}
			hTTP_RESPONSE_V.Response_V1.StatusCode = (ushort)httpStatusCode;
			string myString = HttpReasonPhrase.Get(httpStatusCode);
			uint num = 0u;
			byte[] bytes2 = HeaderEncoding.GetBytes(myString);
			uint num2;
			fixed (byte* pReason = bytes2)
			{
				hTTP_RESPONSE_V.Response_V1.pReason = (sbyte*)pReason;
				hTTP_RESPONSE_V.Response_V1.ReasonLength = (ushort)bytes2.Length;
				byte[] array3 = new byte[1] { 48 };
				fixed (byte* pRawValue = array3)
				{
					(&hTTP_RESPONSE_V.Response_V1.Headers.KnownHeaders)[11].pRawValue = (sbyte*)pRawValue;
					(&hTTP_RESPONSE_V.Response_V1.Headers.KnownHeaders)[11].RawValueLength = (ushort)array3.Length;
					hTTP_RESPONSE_V.Response_V1.Headers.UnknownHeaderCount = 0;
					num2 = HttpApi.HttpSendHttpResponse(_requestQueue.Handle, requestId, 0u, &hTTP_RESPONSE_V, null, &num, SafeLocalFree.Zero, 0u, SafeNativeOverlapped.Zero, IntPtr.Zero);
				}
			}
			if (num2 != 0)
			{
				HttpApi.HttpCancelHttpRequest(_requestQueue.Handle, requestId, IntPtr.Zero);
			}
		}
		finally
		{
			if (list != null)
			{
				foreach (GCHandle item2 in list)
				{
					if (item2.IsAllocated)
					{
						item2.Free();
					}
				}
			}
		}
	}

	private void CheckDisposed()
	{
		if (_state == State.Disposed)
		{
			throw new ObjectDisposedException(GetType().FullName);
		}
	}
}
