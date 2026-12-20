using System;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Extensions.Logging;

namespace Microsoft.Net.Http.Server;

internal class RequestQueue
{
	private static readonly int BindingInfoSize = Marshal.SizeOf<HttpApi.HTTP_BINDING_INFO>();

	private readonly UrlGroup _urlGroup;

	private readonly ILogger _logger;

	private bool _disposed;

	internal SafeHandle Handle { get; }

	internal ThreadPoolBoundHandle BoundHandle { get; }

	internal RequestQueue(UrlGroup urlGroup, ILogger logger)
	{
		_urlGroup = urlGroup;
		_logger = logger;
		HttpRequestQueueV2Handle pReqQueueHandle = null;
		uint num = HttpApi.HttpCreateRequestQueue(HttpApi.Version, null, null, 0u, out pReqQueueHandle);
		if (num != 0)
		{
			throw new WebListenerException((int)num);
		}
		if (WebListener.SkipIOCPCallbackOnSuccess && !UnsafeNclNativeMethods.SetFileCompletionNotificationModes(pReqQueueHandle, UnsafeNclNativeMethods.FileCompletionNotificationModes.SkipCompletionPortOnSuccess | UnsafeNclNativeMethods.FileCompletionNotificationModes.SkipSetEventOnHandle))
		{
			throw new WebListenerException(Marshal.GetLastWin32Error());
		}
		Handle = pReqQueueHandle;
		BoundHandle = ThreadPoolBoundHandle.BindHandle(Handle);
	}

	internal unsafe void AttachToUrlGroup()
	{
		CheckDisposed();
		HttpApi.HTTP_BINDING_INFO hTTP_BINDING_INFO = new HttpApi.HTTP_BINDING_INFO
		{
			Flags = HttpApi.HTTP_FLAGS.HTTP_RECEIVE_REQUEST_FLAG_COPY_BODY,
			RequestQueueHandle = Handle.DangerousGetHandle()
		};
		IntPtr info = new IntPtr(&hTTP_BINDING_INFO);
		_urlGroup.SetProperty(HttpApi.HTTP_SERVER_PROPERTY.HttpServerBindingProperty, info, (uint)BindingInfoSize);
	}

	internal unsafe void DetachFromUrlGroup()
	{
		CheckDisposed();
		HttpApi.HTTP_BINDING_INFO hTTP_BINDING_INFO = new HttpApi.HTTP_BINDING_INFO
		{
			Flags = HttpApi.HTTP_FLAGS.NONE,
			RequestQueueHandle = IntPtr.Zero
		};
		IntPtr info = new IntPtr(&hTTP_BINDING_INFO);
		_urlGroup.SetProperty(HttpApi.HTTP_SERVER_PROPERTY.HttpServerBindingProperty, info, (uint)BindingInfoSize, throwOnError: false);
	}

	internal unsafe void SetLengthLimit(long length)
	{
		CheckDisposed();
		uint num = HttpApi.HttpSetRequestQueueProperty(Handle, HttpApi.HTTP_SERVER_PROPERTY.HttpServerQueueLengthProperty, new IntPtr(&length), (uint)Marshal.SizeOf<long>(), 0u, IntPtr.Zero);
		if (num != 0)
		{
			throw new WebListenerException((int)num);
		}
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			BoundHandle.Dispose();
			Handle.Dispose();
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
