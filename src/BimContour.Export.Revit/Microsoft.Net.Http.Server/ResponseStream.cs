using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Microsoft.Net.Http.Server;

internal class ResponseStream : Stream
{
	private RequestContext _requestContext;

	private long _leftToWrite = long.MinValue;

	private bool _skipWrites;

	private bool _disposed;

	private ResponseStreamAsyncResult _lastWrite;

	internal RequestContext RequestContext => _requestContext;

	private SafeHandle RequestQueueHandle => RequestContext.Server.RequestQueue.Handle;

	private ulong RequestId => RequestContext.Request.RequestId;

	private ILogger Logger => RequestContext.Server.Logger;

	internal bool ThrowWriteExceptions => RequestContext.Server.Settings.ThrowWriteExceptions;

	internal bool IsDisposed => _disposed;

	public override bool CanSeek => false;

	public override bool CanWrite => true;

	public override bool CanRead => false;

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

	internal ResponseStream(RequestContext requestContext)
	{
		_requestContext = requestContext;
	}

	public override void Flush()
	{
		if (!_disposed)
		{
			FlushInternal(endOfRequest: false);
		}
	}

	private unsafe void FlushInternal(bool endOfRequest, ArraySegment<byte> data = default(ArraySegment<byte>))
	{
		if (_skipWrites)
		{
			return;
		}
		bool hasStarted = _requestContext.Response.HasStarted;
		if (((data.Count == 0) & hasStarted) && !endOfRequest)
		{
			return;
		}
		HttpApi.HTTP_FLAGS flags = ComputeLeftToWrite(data.Count, endOfRequest);
		if (endOfRequest && _leftToWrite > 0)
		{
			_requestContext.Abort();
			LogHelper.LogError(Logger, "ResponseStream::Dispose", "Fewer bytes were written than were specified in the Content-Length.");
			return;
		}
		uint num = 0u;
		List<GCHandle> pinnedBuffers = PinDataBuffers(endOfRequest, data, out var dataChunks);
		try
		{
			if (!hasStarted)
			{
				num = _requestContext.Response.SendHeaders(dataChunks, null, flags, isOpaqueUpgrade: false);
			}
			else
			{
				fixed (HttpApi.HTTP_DATA_CHUNK* pEntityChunks = dataChunks)
				{
					num = HttpApi.HttpSendResponseEntityBody(RequestQueueHandle, RequestId, (uint)flags, (ushort)dataChunks.Length, pEntityChunks, null, SafeLocalFree.Zero, 0u, SafeNativeOverlapped.Zero, IntPtr.Zero);
				}
			}
		}
		finally
		{
			FreeDataBuffers(pinnedBuffers);
		}
		if (num != 0 && num != 38 && (!endOfRequest || (num != 1229 && num != 87)))
		{
			if (ThrowWriteExceptions)
			{
				IOException ex = new IOException(string.Empty, new WebListenerException((int)num));
				LogHelper.LogException(Logger, "Flush", ex);
				Abort();
				throw ex;
			}
			LogHelper.LogDebug(Logger, "Flush", $"Ignored write exception: {num}");
			Abort(dispose: false);
		}
	}

	private List<GCHandle> PinDataBuffers(bool endOfRequest, ArraySegment<byte> data, out HttpApi.HTTP_DATA_CHUNK[] dataChunks)
	{
		List<GCHandle> list = new List<GCHandle>();
		bool flag = _requestContext.Response.BoundaryType == BoundaryType.Chunked;
		int chunkIndex = 0;
		if ((flag && data.Count == 0) & endOfRequest)
		{
			dataChunks = new HttpApi.HTTP_DATA_CHUNK[1];
			SetDataChunk(dataChunks, ref chunkIndex, list, new ArraySegment<byte>(Helpers.ChunkTerminator));
			return list;
		}
		if (data.Count == 0)
		{
			dataChunks = new HttpApi.HTTP_DATA_CHUNK[0];
			return list;
		}
		int num = 1;
		if (flag)
		{
			num += 2;
			if (endOfRequest)
			{
				num++;
			}
		}
		dataChunks = new HttpApi.HTTP_DATA_CHUNK[num];
		if (flag)
		{
			ArraySegment<byte> chunkHeader = Helpers.GetChunkHeader(data.Count);
			SetDataChunk(dataChunks, ref chunkIndex, list, chunkHeader);
		}
		SetDataChunk(dataChunks, ref chunkIndex, list, data);
		if (flag)
		{
			SetDataChunk(dataChunks, ref chunkIndex, list, new ArraySegment<byte>(Helpers.CRLF));
			if (endOfRequest)
			{
				SetDataChunk(dataChunks, ref chunkIndex, list, new ArraySegment<byte>(Helpers.ChunkTerminator));
			}
		}
		return list;
	}

	private static void SetDataChunk(HttpApi.HTTP_DATA_CHUNK[] chunks, ref int chunkIndex, List<GCHandle> pins, ArraySegment<byte> buffer)
	{
		GCHandle item = GCHandle.Alloc(buffer.Array, GCHandleType.Pinned);
		pins.Add(item);
		chunks[chunkIndex].DataChunkType = HttpApi.HTTP_DATA_CHUNK_TYPE.HttpDataChunkFromMemory;
		chunks[chunkIndex].fromMemory.pBuffer = item.AddrOfPinnedObject() + buffer.Offset;
		chunks[chunkIndex].fromMemory.BufferLength = (uint)buffer.Count;
		chunkIndex++;
	}

	private void FreeDataBuffers(List<GCHandle> pinnedBuffers)
	{
		foreach (GCHandle pinnedBuffer in pinnedBuffers)
		{
			if (pinnedBuffer.IsAllocated)
			{
				pinnedBuffer.Free();
			}
		}
	}

	public override Task FlushAsync(CancellationToken cancellationToken)
	{
		if (_disposed)
		{
			return Helpers.CompletedTask();
		}
		return FlushInternalAsync(default, cancellationToken);
	}

	private unsafe Task FlushInternalAsync(ArraySegment<byte> data, CancellationToken cancellationToken)
	{
		if (_skipWrites)
		{
			return Helpers.CompletedTask();
		}
		bool hasStarted = _requestContext.Response.HasStarted;
		if ((data.Count == 0) & hasStarted)
		{
			return Helpers.CompletedTask();
		}
		if (cancellationToken.IsCancellationRequested)
		{
			Abort(ThrowWriteExceptions);
			return Helpers.CanceledTask<int>();
		}
		HttpApi.HTTP_FLAGS hTTP_FLAGS = ComputeLeftToWrite(data.Count);
		uint num = 0u;
		bool chunked = _requestContext.Response.BoundaryType == BoundaryType.Chunked;
		ResponseStreamAsyncResult responseStreamAsyncResult = new ResponseStreamAsyncResult(this, data, chunked, cancellationToken);
		uint numBytes = 0u;
		try
		{
			if (!hasStarted)
			{
				num = _requestContext.Response.SendHeaders(null, responseStreamAsyncResult, hTTP_FLAGS, isOpaqueUpgrade: false);
				numBytes = responseStreamAsyncResult.BytesSent;
			}
			else
			{
				num = HttpApi.HttpSendResponseEntityBody(RequestQueueHandle, RequestId, (uint)hTTP_FLAGS, responseStreamAsyncResult.DataChunkCount, responseStreamAsyncResult.DataChunks, &numBytes, SafeLocalFree.Zero, 0u, responseStreamAsyncResult.NativeOverlapped, IntPtr.Zero);
			}
		}
		catch (Exception exception)
		{
			LogHelper.LogException(Logger, "FlushAsync", exception);
			responseStreamAsyncResult.Dispose();
			Abort();
			throw;
		}
		if (num != 0 && num != 997)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				LogHelper.LogDebug(Logger, "FlushAsync", $"Write cancelled with error code: {num}");
				responseStreamAsyncResult.Cancel(ThrowWriteExceptions);
			}
			else
			{
				if (ThrowWriteExceptions)
				{
					responseStreamAsyncResult.Dispose();
					Exception ex = new IOException(string.Empty, new WebListenerException((int)num));
					LogHelper.LogException(Logger, "FlushAsync", ex);
					Abort();
					throw ex;
				}
				LogHelper.LogDebug(Logger, "FlushAsync", $"Ignored write exception: {num}");
				responseStreamAsyncResult.FailSilently();
			}
		}
		if (num == 0 && WebListener.SkipIOCPCallbackOnSuccess)
		{
			responseStreamAsyncResult.IOCompleted(num, numBytes);
		}
		if ((hTTP_FLAGS & HttpApi.HTTP_FLAGS.HTTP_SEND_RESPONSE_FLAG_MORE_DATA) == 0)
		{
			_lastWrite = responseStreamAsyncResult;
		}
		return responseStreamAsyncResult.Task;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotSupportedException(Resources.Exception_NoSeek);
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException(Resources.Exception_NoSeek);
	}

	public override int Read([In][Out] byte[] buffer, int offset, int count)
	{
		throw new InvalidOperationException(Resources.Exception_WriteOnlyStream);
	}

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
	{
		throw new InvalidOperationException(Resources.Exception_WriteOnlyStream);
	}

	public override int EndRead(IAsyncResult asyncResult)
	{
		throw new InvalidOperationException(Resources.Exception_WriteOnlyStream);
	}

	internal void Abort(bool dispose = true)
	{
		if (dispose)
		{
			_disposed = true;
		}
		else
		{
			_skipWrites = true;
		}
		_requestContext.Abort();
	}

	private HttpApi.HTTP_FLAGS ComputeLeftToWrite(long writeCount, bool endOfRequest = false)
	{
		HttpApi.HTTP_FLAGS hTTP_FLAGS = HttpApi.HTTP_FLAGS.NONE;
		if (!_requestContext.Response.HasComputedHeaders)
		{
			hTTP_FLAGS = _requestContext.Response.ComputeHeaders(writeCount, endOfRequest);
		}
		if (_leftToWrite == long.MinValue)
		{
			if (_requestContext.Request.IsHeadMethod)
			{
				_leftToWrite = 0L;
			}
			else if (_requestContext.Response.BoundaryType == BoundaryType.ContentLength)
			{
				_leftToWrite = _requestContext.Response.ExpectedBodyLength;
			}
			else
			{
				_leftToWrite = -1L;
			}
		}
		if (endOfRequest && _requestContext.Response.BoundaryType == BoundaryType.Close)
		{
			hTTP_FLAGS |= HttpApi.HTTP_FLAGS.HTTP_RECEIVE_REQUEST_FLAG_COPY_BODY;
		}
		else if (!endOfRequest && _leftToWrite != writeCount)
		{
			hTTP_FLAGS |= HttpApi.HTTP_FLAGS.HTTP_SEND_RESPONSE_FLAG_MORE_DATA;
		}
		if (_leftToWrite > 0)
		{
			_leftToWrite -= writeCount;
		}
		if (_leftToWrite == 0L)
		{
			_disposed = true;
		}
		return hTTP_FLAGS;
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		ArraySegment<byte> data = new ArraySegment<byte>(buffer, offset, count);
		CheckDisposed();
		CheckWriteCount(count);
		FlushInternal(endOfRequest: false, data);
	}

	private void CheckWriteCount(long? count)
	{
		long? contentLength = _requestContext.Response.ContentLength;
		if (!_requestContext.Response.HasComputedHeaders && contentLength < count)
		{
			throw new InvalidOperationException("More bytes written than specified in the Content-Length header.");
		}
		if (_requestContext.Response.HasComputedHeaders && _requestContext.Response.BoundaryType == BoundaryType.ContentLength && _leftToWrite < count)
		{
			throw new InvalidOperationException("More bytes written than specified in the Content-Length header.");
		}
	}

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
	{
		return WriteAsync(buffer, offset, count).ToIAsyncResult(callback, state);
	}

	public override void EndWrite(IAsyncResult asyncResult)
	{
		if (asyncResult == null)
		{
			throw new ArgumentNullException("asyncResult");
		}
		((Task)asyncResult).GetAwaiter().GetResult();
	}

	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
	{
		ArraySegment<byte> data = new ArraySegment<byte>(buffer, offset, count);
		CheckDisposed();
		CheckWriteCount(count);
		return FlushInternalAsync(data, cancellationToken);
	}

	internal async Task SendFileAsync(string fileName, long offset, long? count, CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(fileName))
		{
			throw new ArgumentNullException("fileName");
		}
		CheckDisposed();
		CheckWriteCount(count);
		await SendFileAsyncCore(fileName, offset, count, cancellationToken);
	}

	internal unsafe Task SendFileAsyncCore(string fileName, long offset, long? count, CancellationToken cancellationToken)
	{
		if (_skipWrites)
		{
			return Helpers.CompletedTask();
		}
		bool hasStarted = _requestContext.Response.HasStarted;
		if ((count == 0) & hasStarted)
		{
			return Helpers.CompletedTask();
		}
		if (cancellationToken.IsCancellationRequested)
		{
			Abort(ThrowWriteExceptions);
			return Helpers.CanceledTask<int>();
		}
		FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 1, FileOptions.Asynchronous | FileOptions.SequentialScan);
		try
		{
			long length = fileStream.Length;
			if (!count.HasValue)
			{
				count = length - offset;
			}
			if (offset < 0 || offset > length)
			{
				throw new ArgumentOutOfRangeException("offset", offset, string.Empty);
			}
			if (count < 0 || count > length - offset)
			{
				throw new ArgumentOutOfRangeException("count", count, string.Empty);
			}
			CheckWriteCount(count);
		}
		catch
		{
			fileStream.Dispose();
			throw;
		}
		HttpApi.HTTP_FLAGS hTTP_FLAGS = ComputeLeftToWrite(count.Value);
		uint numBytes = 0u;
		bool chunked = _requestContext.Response.BoundaryType == BoundaryType.Chunked;
		ResponseStreamAsyncResult responseStreamAsyncResult = new ResponseStreamAsyncResult(this, fileStream, offset, count.Value, chunked, cancellationToken);
		uint num;
		try
		{
			if (!hasStarted)
			{
				num = _requestContext.Response.SendHeaders(null, responseStreamAsyncResult, hTTP_FLAGS, isOpaqueUpgrade: false);
				numBytes = responseStreamAsyncResult.BytesSent;
			}
			else
			{
				num = HttpApi.HttpSendResponseEntityBody(RequestQueueHandle, RequestId, (uint)hTTP_FLAGS, responseStreamAsyncResult.DataChunkCount, responseStreamAsyncResult.DataChunks, &numBytes, SafeLocalFree.Zero, 0u, responseStreamAsyncResult.NativeOverlapped, IntPtr.Zero);
			}
		}
		catch (Exception exception)
		{
			LogHelper.LogException(Logger, "SendFileAsync", exception);
			responseStreamAsyncResult.Dispose();
			Abort();
			throw;
		}
		if (num != 0 && num != 997)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				LogHelper.LogDebug(Logger, "SendFileAsync", $"Write cancelled with error code: {num}");
				responseStreamAsyncResult.Cancel(ThrowWriteExceptions);
			}
			else
			{
				if (ThrowWriteExceptions)
				{
					responseStreamAsyncResult.Dispose();
					IOException ex = new IOException(string.Empty, new WebListenerException((int)num));
					LogHelper.LogException(Logger, "SendFileAsync", ex);
					Abort();
					throw ex;
				}
				LogHelper.LogDebug(Logger, "SendFileAsync", $"Ignored write exception: {num}");
				responseStreamAsyncResult.FailSilently();
			}
		}
		if (num == 0 && WebListener.SkipIOCPCallbackOnSuccess)
		{
			responseStreamAsyncResult.IOCompleted(num, numBytes);
		}
		if ((hTTP_FLAGS & HttpApi.HTTP_FLAGS.HTTP_SEND_RESPONSE_FLAG_MORE_DATA) == 0)
		{
			_lastWrite = responseStreamAsyncResult;
		}
		return responseStreamAsyncResult.Task;
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && !_disposed)
			{
				_disposed = true;
				FlushInternal(endOfRequest: true);
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	internal void SwitchToOpaqueMode()
	{
		_leftToWrite = -1L;
	}

	internal void CancelLastWrite()
	{
		ResponseStreamAsyncResult lastWrite = _lastWrite;
		if (lastWrite != null && !lastWrite.IsCompleted)
		{
			UnsafeNclNativeMethods.CancelIoEx(RequestQueueHandle, lastWrite.NativeOverlapped);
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
