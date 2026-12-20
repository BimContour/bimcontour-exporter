using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Microsoft.Net.Http.Server;

internal class ResponseStreamAsyncResult : IAsyncResult, IDisposable
{
	private unsafe static readonly IOCompletionCallback IOCallback = Callback;

	private SafeNativeOverlapped _overlapped;

	private HttpApi.HTTP_DATA_CHUNK[] _dataChunks;

	private FileStream _fileStream;

	private ResponseStream _responseStream;

	private TaskCompletionSource<object> _tcs;

	private uint _bytesSent;

	private CancellationToken _cancellationToken;

	private CancellationTokenRegistration _cancellationRegistration;

	internal SafeNativeOverlapped NativeOverlapped => _overlapped;

	internal Task Task => _tcs.Task;

	internal uint BytesSent
	{
		get
		{
			return _bytesSent;
		}
		set
		{
			_bytesSent = value;
		}
	}

	internal ushort DataChunkCount
	{
		get
		{
			if (_dataChunks == null)
			{
				return 0;
			}
			return (ushort)_dataChunks.Length;
		}
	}

	internal unsafe HttpApi.HTTP_DATA_CHUNK* DataChunks
	{
		get
		{
			if (_dataChunks == null)
			{
				return null;
			}
			return (HttpApi.HTTP_DATA_CHUNK*)(void*)Marshal.UnsafeAddrOfPinnedArrayElement(_dataChunks, 0);
		}
	}

	internal bool EndCalled { get; set; }

	public object AsyncState => _tcs.Task.AsyncState;

	public WaitHandle AsyncWaitHandle => ((IAsyncResult)_tcs.Task).AsyncWaitHandle;

	public bool CompletedSynchronously => ((IAsyncResult)_tcs.Task).CompletedSynchronously;

	public bool IsCompleted => _tcs.Task.IsCompleted;

	internal ResponseStreamAsyncResult(ResponseStream responseStream, CancellationToken cancellationToken)
	{
		_responseStream = responseStream;
		_tcs = new TaskCompletionSource<object>();
		CancellationTokenRegistration cancellationRegistration = default;
		if (cancellationToken.CanBeCanceled)
		{
			cancellationRegistration = _responseStream.RequestContext.RegisterForCancellation(cancellationToken);
		}
		_cancellationToken = cancellationToken;
		_cancellationRegistration = cancellationRegistration;
	}

	internal unsafe ResponseStreamAsyncResult(ResponseStream responseStream, ArraySegment<byte> data, bool chunked, CancellationToken cancellationToken)
		: this(responseStream, cancellationToken)
	{
		ThreadPoolBoundHandle boundHandle = _responseStream.RequestContext.Server.RequestQueue.BoundHandle;
		if (data.Count == 0)
		{
			_dataChunks = null;
			_overlapped = new SafeNativeOverlapped(boundHandle, boundHandle.AllocateNativeOverlapped(IOCallback, this, null));
			return;
		}
		_dataChunks = new HttpApi.HTTP_DATA_CHUNK[1 + (chunked ? 2 : 0)];
		object[] array = new object[_dataChunks.Length + 1];
		array[0] = _dataChunks;
		int chunkIndex = 0;
		int pinIndex = 1;
		ArraySegment<byte> segment = default;
		if (chunked)
		{
			segment = Helpers.GetChunkHeader(data.Count);
			SetDataChunk(_dataChunks, ref chunkIndex, array, ref pinIndex, segment);
		}
		SetDataChunk(_dataChunks, ref chunkIndex, array, ref pinIndex, data);
		if (chunked)
		{
			SetDataChunk(_dataChunks, ref chunkIndex, array, ref pinIndex, new ArraySegment<byte>(Helpers.CRLF));
		}
		_overlapped = new SafeNativeOverlapped(boundHandle, boundHandle.AllocateNativeOverlapped(IOCallback, this, array));
		chunkIndex = 0;
		if (chunked)
		{
			_dataChunks[chunkIndex].fromMemory.pBuffer = Marshal.UnsafeAddrOfPinnedArrayElement(segment.Array, segment.Offset);
			chunkIndex++;
		}
		_dataChunks[chunkIndex].fromMemory.pBuffer = Marshal.UnsafeAddrOfPinnedArrayElement(data.Array, data.Offset);
		chunkIndex++;
		if (chunked)
		{
			_dataChunks[chunkIndex].fromMemory.pBuffer = Marshal.UnsafeAddrOfPinnedArrayElement(Helpers.CRLF, 0);
			chunkIndex++;
		}
	}

	internal unsafe ResponseStreamAsyncResult(ResponseStream responseStream, FileStream fileStream, long offset, long count, bool chunked, CancellationToken cancellationToken)
		: this(responseStream, cancellationToken)
	{
		ThreadPoolBoundHandle boundHandle = responseStream.RequestContext.Server.RequestQueue.BoundHandle;
		_fileStream = fileStream;
		if (count == 0L)
		{
			_dataChunks = null;
			_overlapped = new SafeNativeOverlapped(boundHandle, boundHandle.AllocateNativeOverlapped(IOCallback, this, null));
			return;
		}
		_dataChunks = new HttpApi.HTTP_DATA_CHUNK[(!chunked) ? 1 : 3];
		object[] array = new object[_dataChunks.Length];
		array[_dataChunks.Length - 1] = _dataChunks;
		ArraySegment<byte> arraySegment = default;
		if (chunked)
		{
			arraySegment = Helpers.GetChunkHeader(count);
			_dataChunks[0].DataChunkType = HttpApi.HTTP_DATA_CHUNK_TYPE.HttpDataChunkFromMemory;
			_dataChunks[0].fromMemory.BufferLength = (uint)arraySegment.Count;
			array[0] = arraySegment.Array;
			_dataChunks[1].DataChunkType = HttpApi.HTTP_DATA_CHUNK_TYPE.HttpDataChunkFromFileHandle;
			_dataChunks[1].fromFile.offset = (ulong)offset;
			_dataChunks[1].fromFile.count = (ulong)count;
			_dataChunks[1].fromFile.fileHandle = _fileStream.SafeFileHandle.DangerousGetHandle();
			_dataChunks[2].DataChunkType = HttpApi.HTTP_DATA_CHUNK_TYPE.HttpDataChunkFromMemory;
			_dataChunks[2].fromMemory.BufferLength = (uint)Helpers.CRLF.Length;
			array[1] = Helpers.CRLF;
		}
		else
		{
			_dataChunks[0].DataChunkType = HttpApi.HTTP_DATA_CHUNK_TYPE.HttpDataChunkFromFileHandle;
			_dataChunks[0].fromFile.offset = (ulong)offset;
			_dataChunks[0].fromFile.count = (ulong)count;
			_dataChunks[0].fromFile.fileHandle = _fileStream.SafeFileHandle.DangerousGetHandle();
		}
		_overlapped = new SafeNativeOverlapped(boundHandle, boundHandle.AllocateNativeOverlapped(IOCallback, this, array));
		if (chunked)
		{
			_dataChunks[0].fromMemory.pBuffer = Marshal.UnsafeAddrOfPinnedArrayElement(arraySegment.Array, arraySegment.Offset);
			_dataChunks[2].fromMemory.pBuffer = Marshal.UnsafeAddrOfPinnedArrayElement(Helpers.CRLF, 0);
		}
	}

	private static void SetDataChunk(HttpApi.HTTP_DATA_CHUNK[] chunks, ref int chunkIndex, object[] objectsToPin, ref int pinIndex, ArraySegment<byte> segment)
	{
		objectsToPin[pinIndex] = segment.Array;
		pinIndex++;
		chunks[chunkIndex].DataChunkType = HttpApi.HTTP_DATA_CHUNK_TYPE.HttpDataChunkFromMemory;
		chunks[chunkIndex].fromMemory.BufferLength = (uint)segment.Count;
		chunkIndex++;
	}

	internal void IOCompleted(uint errorCode)
	{
		IOCompleted(this, errorCode, BytesSent);
	}

	internal void IOCompleted(uint errorCode, uint numBytes)
	{
		IOCompleted(this, errorCode, numBytes);
	}

	private static void IOCompleted(ResponseStreamAsyncResult asyncResult, uint errorCode, uint numBytes)
	{
		ILogger logger = asyncResult._responseStream.RequestContext.Logger;
		try
		{
			if (errorCode != 0 && errorCode != 38)
			{
				if (asyncResult._cancellationToken.IsCancellationRequested)
				{
					LogHelper.LogDebug(logger, "FlushAsync.IOCompleted", $"Write cancelled with error code: {errorCode}");
					asyncResult.Cancel(asyncResult._responseStream.ThrowWriteExceptions);
				}
				else if (asyncResult._responseStream.ThrowWriteExceptions)
				{
					IOException ex = new IOException(string.Empty, new WebListenerException((int)errorCode));
					LogHelper.LogException(logger, "FlushAsync.IOCompleted", ex);
					asyncResult.Fail(ex);
				}
				else
				{
					LogHelper.LogDebug(logger, "FlushAsync.IOCompleted", $"Ignored write exception: {errorCode}");
					asyncResult.FailSilently();
				}
			}
			else
			{
				_ = asyncResult._dataChunks;
				asyncResult.Complete();
			}
		}
		catch (Exception ex2)
		{
			LogHelper.LogException(logger, "FlushAsync.IOCompleted", ex2);
			asyncResult.Fail(ex2);
		}
	}

	private unsafe static void Callback(uint errorCode, uint numBytes, NativeOverlapped* nativeOverlapped)
	{
		IOCompleted((ResponseStreamAsyncResult)ThreadPoolBoundHandle.GetNativeOverlappedState(nativeOverlapped), errorCode, numBytes);
	}

	internal void Complete()
	{
		Dispose();
		_tcs.TrySetResult(null);
	}

	internal void FailSilently()
	{
		Dispose();
		_responseStream.Abort(dispose: false);
		_tcs.TrySetResult(null);
	}

	internal void Cancel(bool dispose)
	{
		Dispose();
		_responseStream.Abort(dispose);
		_tcs.TrySetCanceled();
	}

	internal void Fail(Exception ex)
	{
		Dispose();
		_responseStream.Abort();
		_tcs.TrySetException(ex);
	}

	public void Dispose()
	{
		if (_overlapped != null)
		{
			_overlapped.Dispose();
		}
		if (_fileStream != null)
		{
			_fileStream.Dispose();
		}
		_cancellationRegistration.Dispose();
	}
}
