using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Authentication.ExtendedProtection;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Microsoft.Net.Http.Server;

internal sealed class ClientCertLoader : IAsyncResult, IDisposable
{
	private const uint CertBoblSize = 1500u;

	private unsafe static readonly IOCompletionCallback IOCallback = WaitCallback;

	private static readonly int RequestChannelBindStatusSize = Marshal.SizeOf<HttpApi.HTTP_REQUEST_CHANNEL_BIND_STATUS>();

	private SafeNativeOverlapped _overlapped;

	private byte[] _backingBuffer;

	private unsafe HttpApi.HTTP_SSL_CLIENT_CERT_INFO* _memoryBlob;

	private uint _size;

	private TaskCompletionSource<object> _tcs;

	private RequestContext _requestContext;

	private int _clientCertError;

	private X509Certificate2 _clientCert;

	private Exception _clientCertException;

	private CancellationTokenRegistration _cancellationRegistration;

	internal SafeHandle RequestQueueHandle => _requestContext.Server.RequestQueue.Handle;

	internal X509Certificate2 ClientCert => _clientCert;

	internal int ClientCertError => _clientCertError;

	internal Exception ClientCertException => _clientCertException;

	private RequestContext RequestContext => _requestContext;

	private Task Task => _tcs.Task;

	private SafeNativeOverlapped NativeOverlapped => _overlapped;

	private unsafe HttpApi.HTTP_SSL_CLIENT_CERT_INFO* RequestBlob => _memoryBlob;

	public object AsyncState => _tcs.Task.AsyncState;

	public WaitHandle AsyncWaitHandle => ((IAsyncResult)_tcs.Task).AsyncWaitHandle;

	public bool CompletedSynchronously => ((IAsyncResult)_tcs.Task).CompletedSynchronously;

	public bool IsCompleted => _tcs.Task.IsCompleted;

	internal ClientCertLoader(RequestContext requestContext, CancellationToken cancellationToken)
	{
		_requestContext = requestContext;
		_tcs = new TaskCompletionSource<object>();
		Reset(1500u);
		if (cancellationToken.CanBeCanceled)
		{
			_cancellationRegistration = RequestContext.RegisterForCancellation(cancellationToken);
		}
	}

	private unsafe void Reset(uint size)
	{
		if (size != _size)
		{
			if (_size != 0)
			{
				_overlapped.Dispose();
			}
			_size = size;
			if (size == 0)
			{
				_overlapped = null;
				_memoryBlob = null;
				_backingBuffer = null;
			}
			else
			{
				_backingBuffer = new byte[checked((int)size)];
				ThreadPoolBoundHandle boundHandle = RequestContext.Server.RequestQueue.BoundHandle;
				_overlapped = new SafeNativeOverlapped(boundHandle, boundHandle.AllocateNativeOverlapped(IOCallback, this, _backingBuffer));
				_memoryBlob = (HttpApi.HTTP_SSL_CLIENT_CERT_INFO*)(void*)Marshal.UnsafeAddrOfPinnedArrayElement(_backingBuffer, 0);
			}
		}
	}

	internal unsafe Task LoadClientCertificateAsync()
	{
		uint num = 1500u;
		bool flag;
		do
		{
			flag = false;
			uint num2 = 0u;
			uint num3 = HttpApi.HttpReceiveClientCertificate(RequestQueueHandle, RequestContext.Request.UConnectionId, 0u, RequestBlob, num, &num2, NativeOverlapped);
			switch (num3)
			{
			case 234u:
			{
				HttpApi.HTTP_SSL_CLIENT_CERT_INFO* requestBlob = RequestBlob;
				num = num2 + requestBlob->CertEncodedSize;
				Reset(num);
				flag = true;
				continue;
			}
			case 1168u:
				Complete(0, null);
				continue;
			case 0u:
				if (!WebListener.SkipIOCPCallbackOnSuccess)
				{
					break;
				}
				IOCompleted(num3, num2);
				continue;
			}
			if (num3 != 0 && num3 != 997)
			{
				Fail(new WebListenerException((int)num3));
			}
		}
		while (flag);
		return Task;
	}

	private void Complete(int certErrors, X509Certificate2 cert)
	{
		_clientCert = cert;
		_clientCertError = certErrors;
		Dispose();
		_tcs.TrySetResult(null);
	}

	private void Fail(Exception ex)
	{
		_clientCertException = ex;
		Dispose();
		_tcs.TrySetResult(null);
	}

	private void IOCompleted(uint errorCode, uint numBytes)
	{
		IOCompleted(this, errorCode, numBytes);
	}

	private unsafe static void IOCompleted(ClientCertLoader asyncResult, uint errorCode, uint numBytes)
	{
		RequestContext requestContext = asyncResult.RequestContext;
		try
		{
			if (errorCode == 234)
			{
				HttpApi.HTTP_SSL_CLIENT_CERT_INFO* requestBlob = asyncResult.RequestBlob;
				asyncResult.Reset(numBytes + requestBlob->CertEncodedSize);
				uint num = 0u;
				errorCode = HttpApi.HttpReceiveClientCertificate(requestContext.Server.RequestQueue.Handle, requestContext.Request.UConnectionId, 0u, asyncResult._memoryBlob, asyncResult._size, &num, asyncResult._overlapped);
				switch (errorCode)
				{
				case 0u:
					if (!WebListener.SkipIOCPCallbackOnSuccess)
					{
						return;
					}
					break;
				case 997u:
					return;
				}
			}
			switch (errorCode)
			{
			case 1168u:
				asyncResult.Complete(0, null);
				break;
			default:
				asyncResult.Fail(new WebListenerException((int)errorCode));
				break;
			case 0u:
			{
				HttpApi.HTTP_SSL_CLIENT_CERT_INFO* memoryBlob = asyncResult._memoryBlob;
				if (memoryBlob == null)
				{
					asyncResult.Complete(0, null);
				}
				else if (memoryBlob->pCertEncoded != null)
				{
					try
					{
						byte[] array = new byte[memoryBlob->CertEncodedSize];
						Marshal.Copy((IntPtr)memoryBlob->pCertEncoded, array, 0, array.Length);
						asyncResult.Complete((int)memoryBlob->CertFlags, new X509Certificate2(array));
						break;
					}
					catch (CryptographicException ex)
					{
						asyncResult.Fail(ex);
						break;
					}
					catch (SecurityException ex2)
					{
						asyncResult.Fail(ex2);
						break;
					}
				}
				break;
			}
			}
		}
		catch (Exception ex3)
		{
			asyncResult.Fail(ex3);
		}
	}

	private unsafe static void WaitCallback(uint errorCode, uint numBytes, NativeOverlapped* nativeOverlapped)
	{
		IOCompleted((ClientCertLoader)ThreadPoolBoundHandle.GetNativeOverlappedState(nativeOverlapped), errorCode, numBytes);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	private unsafe void Dispose(bool disposing)
	{
		if (disposing)
		{
			_cancellationRegistration.Dispose();
			if (_overlapped != null)
			{
				_memoryBlob = null;
				_overlapped.Dispose();
			}
		}
	}

	internal unsafe static ChannelBinding GetChannelBindingFromTls(RequestQueue requestQueue, ulong connectionId, ILogger logger)
	{
		int num = RequestChannelBindStatusSize + 128;
		byte[] array = null;
		SafeLocalFreeChannelBinding safeLocalFreeChannelBinding = null;
		uint num2 = 0u;
		uint num3;
		do
		{
			array = new byte[num];
			fixed (byte* ptr = array)
			{
				num3 = HttpApi.HttpReceiveClientCertificate(requestQueue.Handle, connectionId, 1u, ptr, (uint)num, &num2, SafeNativeOverlapped.Zero);
				switch (num3)
				{
				case 0u:
				{
					int tokenOffsetFromBlob = GetTokenOffsetFromBlob((IntPtr)ptr);
					int tokenSizeFromBlob2 = GetTokenSizeFromBlob((IntPtr)ptr);
					safeLocalFreeChannelBinding = SafeLocalFreeChannelBinding.LocalAlloc(tokenSizeFromBlob2);
					Marshal.Copy(array, tokenOffsetFromBlob, safeLocalFreeChannelBinding.DangerousGetHandle(), tokenSizeFromBlob2);
					continue;
				}
				case 234u:
				{
					int tokenSizeFromBlob = GetTokenSizeFromBlob((IntPtr)ptr);
					num = RequestChannelBindStatusSize + tokenSizeFromBlob;
					continue;
				}
				case 87u:
					LogHelper.LogError(logger, "GetChannelBindingFromTls", "Channel binding is not supported.");
					return null;
				default:
					LogHelper.LogException(logger, "GetChannelBindingFromTls", new WebListenerException((int)num3));
					break;
				}
			}
			break;
		}
		while (num3 != 0);
		return safeLocalFreeChannelBinding;
	}

	private static int GetTokenOffsetFromBlob(IntPtr blob)
	{
		return (int)IntPtrHelper.Subtract(Marshal.ReadIntPtr(blob, (int)Marshal.OffsetOf<HttpApi.HTTP_REQUEST_CHANNEL_BIND_STATUS>("ChannelToken")), blob);
	}

	private static int GetTokenSizeFromBlob(IntPtr blob)
	{
		return Marshal.ReadInt32(blob, (int)Marshal.OffsetOf<HttpApi.HTTP_REQUEST_CHANNEL_BIND_STATUS>("ChannelTokenSize"));
	}
}
