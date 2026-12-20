using System;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Net.Http.Server;

internal class AsyncAcceptContext : IAsyncResult, IDisposable
{
	internal unsafe static readonly IOCompletionCallback IOCallback = IOWaitCallback;

	private TaskCompletionSource<RequestContext> _tcs;

	private WebListener _server;

	private NativeRequestContext _nativeRequestContext;

	internal Task<RequestContext> Task => _tcs.Task;

	private TaskCompletionSource<RequestContext> Tcs => _tcs;

	internal WebListener Server => _server;

	public object AsyncState => _tcs.Task.AsyncState;

	public WaitHandle AsyncWaitHandle => ((IAsyncResult)_tcs.Task).AsyncWaitHandle;

	public bool CompletedSynchronously => ((IAsyncResult)_tcs.Task).CompletedSynchronously;

	public bool IsCompleted => _tcs.Task.IsCompleted;

	internal AsyncAcceptContext(WebListener server)
	{
		_server = server;
		_tcs = new TaskCompletionSource<RequestContext>();
		_nativeRequestContext = new NativeRequestContext(this);
	}

	private static void IOCompleted(AsyncAcceptContext asyncResult, uint errorCode, uint numBytes)
	{
		bool flag = false;
		try
		{
			if (errorCode != 0 && errorCode != 234)
			{
				asyncResult.Tcs.TrySetException(new WebListenerException((int)errorCode));
				flag = true;
			}
			else
			{
				WebListener server = asyncResult.Server;
				if (errorCode == 0)
				{
					bool flag2 = false;
					try
					{
						if (server.ValidateRequest(asyncResult._nativeRequestContext) && server.ValidateAuth(asyncResult._nativeRequestContext))
						{
							flag2 = true;
							RequestContext result = new RequestContext(server, asyncResult._nativeRequestContext);
							asyncResult.Tcs.TrySetResult(result);
							flag = true;
						}
					}
					catch (Exception)
					{
						server.SendError(asyncResult._nativeRequestContext.RequestId, HttpStatusCode.BadRequest);
						throw;
					}
					finally
					{
						if (flag2)
						{
							asyncResult._nativeRequestContext = (flag ? null : new NativeRequestContext(asyncResult));
						}
						else
						{
							asyncResult._nativeRequestContext.Reset(0uL);
						}
					}
				}
				else
				{
					asyncResult._nativeRequestContext.Reset(asyncResult._nativeRequestContext.RequestId, numBytes);
				}
				if (!flag)
				{
					uint num = asyncResult.QueueBeginGetContext();
					if (num != 0 && num != 997)
					{
						asyncResult.Tcs.TrySetException(new WebListenerException((int)num));
						flag = true;
					}
				}
				if (!flag)
				{
					return;
				}
			}
			if (flag)
			{
				asyncResult.Dispose();
			}
		}
		catch (Exception exception)
		{
			asyncResult.Tcs.TrySetException(exception);
			asyncResult.Dispose();
		}
	}

	private unsafe static void IOWaitCallback(uint errorCode, uint numBytes, NativeOverlapped* nativeOverlapped)
	{
		IOCompleted((AsyncAcceptContext)ThreadPoolBoundHandle.GetNativeOverlappedState(nativeOverlapped), errorCode, numBytes);
	}

	internal unsafe uint QueueBeginGetContext()
	{
		uint num = 0u;
		bool flag;
		do
		{
			flag = false;
			uint num2 = 0u;
			num = HttpApi.HttpReceiveHttpRequest(Server.RequestQueue.Handle, _nativeRequestContext.RequestId, 1u, _nativeRequestContext.NativeRequest, _nativeRequestContext.Size, &num2, _nativeRequestContext.NativeOverlapped);
			if (num == 87 && _nativeRequestContext.RequestId != 0L)
			{
				_nativeRequestContext.RequestId = 0uL;
				flag = true;
				continue;
			}
			switch (num)
			{
			case 234u:
				_nativeRequestContext.Reset(_nativeRequestContext.RequestId, num2);
				flag = true;
				break;
			case 0u:
				if (WebListener.SkipIOCPCallbackOnSuccess)
				{
					IOCompleted(this, num, num2);
				}
				break;
			}
		}
		while (flag);
		return num;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing && _nativeRequestContext != null)
		{
			_nativeRequestContext.ReleasePins();
			_nativeRequestContext.Dispose();
		}
	}
}
