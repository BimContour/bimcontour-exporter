using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Microsoft.Net.Http.Server;

internal class RequestStream : Stream
{
	private const int MaxReadSize = 131072;

	private RequestContext _requestContext;

	private uint _dataChunkOffset;

	private int _dataChunkIndex;

	private bool _closed;

	internal RequestContext RequestContext => _requestContext;

	private SafeHandle RequestQueueHandle => RequestContext.Server.RequestQueue.Handle;

	private ulong RequestId => RequestContext.Request.RequestId;

	private ILogger Logger => RequestContext.Server.Logger;

	public override bool CanSeek => false;

	public override bool CanWrite => false;

	public override bool CanRead => true;

	public override long Length
	{
		get
		{
			throw new NotSupportedException(Resources.Exception_NoSeek);
		}
	}

	public override long Position
	{
		get
		{
			throw new NotSupportedException(Resources.Exception_NoSeek);
		}
		set
		{
			throw new NotSupportedException(Resources.Exception_NoSeek);
		}
	}

	internal RequestStream(RequestContext httpContext)
	{
		_requestContext = httpContext;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotSupportedException(Resources.Exception_NoSeek);
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException(Resources.Exception_NoSeek);
	}

	public override void Flush()
	{
		throw new InvalidOperationException(Resources.Exception_ReadOnlyStream);
	}

	public override Task FlushAsync(CancellationToken cancellationToken)
	{
		throw new InvalidOperationException(Resources.Exception_ReadOnlyStream);
	}

	internal void Abort()
	{
		_closed = true;
		_requestContext.Abort();
	}

	private void ValidateReadBuffer(byte[] buffer, int offset, int size)
	{
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		if (offset < 0 || offset > buffer.Length)
		{
			throw new ArgumentOutOfRangeException("offset", offset, string.Empty);
		}
		if (size <= 0 || size > buffer.Length - offset)
		{
			throw new ArgumentOutOfRangeException("size", size, string.Empty);
		}
	}

	public unsafe override int Read([In][Out] byte[] buffer, int offset, int size)
	{
		ValidateReadBuffer(buffer, offset, size);
		if (_closed)
		{
			return 0;
		}
		uint num = 0u;
		if (_dataChunkIndex != -1)
		{
			num = _requestContext.Request.GetChunks(ref _dataChunkIndex, ref _dataChunkOffset, buffer, offset, size);
		}
		if (_dataChunkIndex == -1 && num < size)
		{
			uint num2 = 0u;
			uint bytesReturned = 0u;
			offset += (int)num;
			size -= (int)num;
			if (size > 131072)
			{
				size = 131072;
			}
			fixed (byte* ptr = buffer)
			{
				uint flags = 0u;
				num2 = HttpApi.HttpReceiveRequestEntityBody(RequestQueueHandle, RequestId, flags, (IntPtr)(ptr + offset), (uint)size, out bytesReturned, SafeNativeOverlapped.Zero);
				num += bytesReturned;
			}
			if (num2 != 0 && num2 != 38)
			{
				Exception ex = new IOException(string.Empty, new WebListenerException((int)num2));
				LogHelper.LogException(Logger, "Read", ex);
				Abort();
				throw ex;
			}
			UpdateAfterRead(num2, num);
		}
		return (int)num;
	}

	internal void UpdateAfterRead(uint statusCode, uint dataRead)
	{
		if (statusCode == 38 || dataRead == 0)
		{
			Dispose();
		}
	}

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int size, AsyncCallback callback, object state)
	{
		ValidateReadBuffer(buffer, offset, size);
		if (_closed)
		{
			RequestStreamAsyncResult requestStreamAsyncResult = new RequestStreamAsyncResult(this, state, callback);
			requestStreamAsyncResult.Complete(0);
			return requestStreamAsyncResult;
		}
		RequestStreamAsyncResult requestStreamAsyncResult2 = null;
		uint num = 0u;
		if (_dataChunkIndex != -1)
		{
			num = _requestContext.Request.GetChunks(ref _dataChunkIndex, ref _dataChunkOffset, buffer, offset, size);
			if (_dataChunkIndex != -1 && num == size)
			{
				requestStreamAsyncResult2 = new RequestStreamAsyncResult(this, state, callback, buffer, offset, 0u);
				requestStreamAsyncResult2.Complete((int)num);
			}
		}
		if (_dataChunkIndex == -1 && num < size)
		{
			uint num2 = 0u;
			offset += (int)num;
			size -= (int)num;
			if (size > 131072)
			{
				size = 131072;
			}
			requestStreamAsyncResult2 = new RequestStreamAsyncResult(this, state, callback, buffer, offset, num);
			uint bytesReturned;
			try
			{
				uint flags = 0u;
				num2 = HttpApi.HttpReceiveRequestEntityBody(RequestQueueHandle, RequestId, flags, requestStreamAsyncResult2.PinnedBuffer, (uint)size, out bytesReturned, requestStreamAsyncResult2.NativeOverlapped);
			}
			catch (Exception exception)
			{
				LogHelper.LogException(Logger, "BeginRead", exception);
				requestStreamAsyncResult2.Dispose();
				throw;
			}
			if (num2 != 0 && num2 != 997)
			{
				requestStreamAsyncResult2.Dispose();
				if (num2 != 38)
				{
					Exception ex = new IOException(string.Empty, new WebListenerException((int)num2));
					LogHelper.LogException(Logger, "BeginRead", ex);
					Abort();
					throw ex;
				}
				requestStreamAsyncResult2 = new RequestStreamAsyncResult(this, state, callback, num);
				requestStreamAsyncResult2.Complete((int)bytesReturned);
			}
			else if (num2 == 0 && WebListener.SkipIOCPCallbackOnSuccess)
			{
				requestStreamAsyncResult2.IOCompleted(num2, bytesReturned);
			}
		}
		return requestStreamAsyncResult2;
	}

	public override int EndRead(IAsyncResult asyncResult)
	{
		if (asyncResult == null)
		{
			throw new ArgumentNullException("asyncResult");
		}
		if (!(asyncResult is RequestStreamAsyncResult requestStreamAsyncResult) || requestStreamAsyncResult.RequestStream != this)
		{
			throw new ArgumentException(Resources.Exception_WrongIAsyncResult, "asyncResult");
		}
		if (requestStreamAsyncResult.EndCalled)
		{
			throw new InvalidOperationException(Resources.Exception_EndCalledMultipleTimes);
		}
		requestStreamAsyncResult.EndCalled = true;
		return requestStreamAsyncResult.Task.Result;
	}

	public override Task<int> ReadAsync(byte[] buffer, int offset, int size, CancellationToken cancellationToken)
	{
		ValidateReadBuffer(buffer, offset, size);
		if (_closed)
		{
			return Task.FromResult(0);
		}
		if (cancellationToken.IsCancellationRequested)
		{
			return Helpers.CanceledTask<int>();
		}
		RequestStreamAsyncResult requestStreamAsyncResult = null;
		uint num = 0u;
		if (_dataChunkIndex != -1)
		{
			num = _requestContext.Request.GetChunks(ref _dataChunkIndex, ref _dataChunkOffset, buffer, offset, size);
			if (_dataChunkIndex != -1 && num == size)
			{
				UpdateAfterRead(0u, num);
				return Task.FromResult((int)num);
			}
		}
		if (_dataChunkIndex == -1 && num < size)
		{
			uint num2 = 0u;
			offset += (int)num;
			size -= (int)num;
			if (size > 131072)
			{
				size = 131072;
			}
			CancellationTokenRegistration cancellationRegistration = default;
			if (cancellationToken.CanBeCanceled)
			{
				cancellationRegistration = RequestContext.RegisterForCancellation(cancellationToken);
			}
			requestStreamAsyncResult = new RequestStreamAsyncResult(this, null, null, buffer, offset, num, cancellationRegistration);
			uint bytesReturned;
			try
			{
				uint flags = 0u;
				num2 = HttpApi.HttpReceiveRequestEntityBody(RequestQueueHandle, RequestId, flags, requestStreamAsyncResult.PinnedBuffer, (uint)size, out bytesReturned, requestStreamAsyncResult.NativeOverlapped);
			}
			catch (Exception exception)
			{
				requestStreamAsyncResult.Dispose();
				Abort();
				LogHelper.LogException(Logger, "ReadAsync", exception);
				throw;
			}
			if (num2 != 0 && num2 != 997)
			{
				requestStreamAsyncResult.Dispose();
				if (num2 == 38)
				{
					uint num3 = num + bytesReturned;
					UpdateAfterRead(num2, num3);
					return Task.FromResult((int)num3);
				}
				Exception ex = new IOException(string.Empty, new WebListenerException((int)num2));
				LogHelper.LogException(Logger, "ReadAsync", ex);
				Abort();
				throw ex;
			}
			if (num2 == 0 && WebListener.SkipIOCPCallbackOnSuccess)
			{
				requestStreamAsyncResult.Dispose();
				uint num4 = num + bytesReturned;
				UpdateAfterRead(num2, num4);
				return Task.FromResult((int)num4);
			}
		}
		return requestStreamAsyncResult.Task;
	}

	public override void Write(byte[] buffer, int offset, int size)
	{
		throw new InvalidOperationException(Resources.Exception_ReadOnlyStream);
	}

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int size, AsyncCallback callback, object state)
	{
		throw new InvalidOperationException(Resources.Exception_ReadOnlyStream);
	}

	public override void EndWrite(IAsyncResult asyncResult)
	{
		throw new InvalidOperationException(Resources.Exception_ReadOnlyStream);
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			_closed = true;
		}
		finally
		{
			base.Dispose(disposing);
		}
	}
}
