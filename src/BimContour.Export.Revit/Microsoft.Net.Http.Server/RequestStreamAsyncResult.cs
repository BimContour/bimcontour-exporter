using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Net.Http.Server;

internal class RequestStreamAsyncResult : IAsyncResult, IDisposable
{
	private unsafe static readonly IOCompletionCallback IOCallback = Callback;

	private SafeNativeOverlapped _overlapped;

	private IntPtr _pinnedBuffer;

	private uint _dataAlreadyRead;

	private TaskCompletionSource<int> _tcs;

	private RequestStream _requestStream;

	private AsyncCallback _callback;

	private CancellationTokenRegistration _cancellationRegistration;

	internal RequestStream RequestStream => _requestStream;

	internal SafeNativeOverlapped NativeOverlapped => _overlapped;

	internal IntPtr PinnedBuffer => _pinnedBuffer;

	internal uint DataAlreadyRead => _dataAlreadyRead;

	internal Task<int> Task => _tcs.Task;

	internal bool EndCalled { get; set; }

	public object AsyncState => _tcs.Task.AsyncState;

	public WaitHandle AsyncWaitHandle => ((IAsyncResult)_tcs.Task).AsyncWaitHandle;

	public bool CompletedSynchronously => ((IAsyncResult)_tcs.Task).CompletedSynchronously;

	public bool IsCompleted => _tcs.Task.IsCompleted;

	internal RequestStreamAsyncResult(RequestStream requestStream, object userState, AsyncCallback callback)
	{
		_requestStream = requestStream;
		_tcs = new TaskCompletionSource<int>(userState);
		_callback = callback;
	}

	internal RequestStreamAsyncResult(RequestStream requestStream, object userState, AsyncCallback callback, uint dataAlreadyRead)
		: this(requestStream, userState, callback)
	{
		_dataAlreadyRead = dataAlreadyRead;
	}

	internal RequestStreamAsyncResult(RequestStream requestStream, object userState, AsyncCallback callback, byte[] buffer, int offset, uint dataAlreadyRead)
		: this(requestStream, userState, callback, buffer, offset, dataAlreadyRead, default)
	{
	}

	internal unsafe RequestStreamAsyncResult(RequestStream requestStream, object userState, AsyncCallback callback, byte[] buffer, int offset, uint dataAlreadyRead, CancellationTokenRegistration cancellationRegistration)
		: this(requestStream, userState, callback)
	{
		_dataAlreadyRead = dataAlreadyRead;
		ThreadPoolBoundHandle boundHandle = requestStream.RequestContext.Server.RequestQueue.BoundHandle;
		_overlapped = new SafeNativeOverlapped(boundHandle, boundHandle.AllocateNativeOverlapped(IOCallback, this, buffer));
		_pinnedBuffer = Marshal.UnsafeAddrOfPinnedArrayElement(buffer, offset);
		_cancellationRegistration = cancellationRegistration;
	}

	internal void IOCompleted(uint errorCode, uint numBytes)
	{
		IOCompleted(this, errorCode, numBytes);
	}

	private static void IOCompleted(RequestStreamAsyncResult asyncResult, uint errorCode, uint numBytes)
	{
		try
		{
			if (errorCode != 0 && errorCode != 38)
			{
				asyncResult.Fail(new IOException(string.Empty, new WebListenerException((int)errorCode)));
			}
			else
			{
				asyncResult.Complete((int)numBytes, errorCode);
			}
		}
		catch (Exception ex)
		{
			asyncResult.Fail(ex);
		}
	}

	private unsafe static void Callback(uint errorCode, uint numBytes, NativeOverlapped* nativeOverlapped)
	{
		IOCompleted((RequestStreamAsyncResult)ThreadPoolBoundHandle.GetNativeOverlappedState(nativeOverlapped), errorCode, numBytes);
	}

	internal void Complete(int read, uint errorCode = 0u)
	{
		if (_tcs.TrySetResult(read + (int)DataAlreadyRead))
		{
			RequestStream.UpdateAfterRead(errorCode, (uint)(read + DataAlreadyRead));
			if (_callback != null)
			{
				try
				{
					_callback(this);
				}
				catch (Exception)
				{
				}
			}
		}
		Dispose();
	}

	internal void Fail(Exception ex)
	{
		if (_tcs.TrySetException(ex) && _callback != null)
		{
			try
			{
				_callback(this);
			}
			catch (Exception)
			{
			}
		}
		Dispose();
		_requestStream.Abort();
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			if (_overlapped != null)
			{
				_overlapped.Dispose();
			}
			_cancellationRegistration.Dispose();
		}
	}
}
