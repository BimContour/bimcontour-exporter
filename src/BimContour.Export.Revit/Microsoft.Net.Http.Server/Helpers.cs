using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Net.Http.Server;

internal static class Helpers
{
	internal static readonly byte[] ChunkTerminator = new byte[5] { 48, 13, 10, 13, 10 };

	internal static readonly byte[] CRLF = new byte[2] { 13, 10 };

	internal static Task CompletedTask()
	{
		return Task.FromResult<object>(null);
	}

	internal static Task<T> CanceledTask<T>()
	{
		TaskCompletionSource<T> taskCompletionSource = new TaskCompletionSource<T>();
		taskCompletionSource.TrySetCanceled();
		return taskCompletionSource.Task;
	}

	internal static ConfiguredTaskAwaitable SupressContext(this Task task)
	{
		return task.ConfigureAwait(continueOnCapturedContext: false);
	}

	internal static ConfiguredTaskAwaitable<T> SupressContext<T>(this Task<T> task)
	{
		return task.ConfigureAwait(continueOnCapturedContext: false);
	}

	internal static IAsyncResult ToIAsyncResult(this Task task, AsyncCallback callback, object state)
	{
		TaskCompletionSource<int> tcs = new TaskCompletionSource<int>(state);
		task.ContinueWith((Task t) =>
		{
			if (t.IsFaulted)
			{
				tcs.TrySetException(t.Exception.InnerExceptions);
			}
			else if (t.IsCanceled)
			{
				tcs.TrySetCanceled();
			}
			else
			{
				tcs.TrySetResult(0);
			}
			if (callback != null)
			{
				callback(tcs.Task);
			}
		}, CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default);
		return tcs.Task;
	}

	internal static ArraySegment<byte> GetChunkHeader(long size)
	{
		if (size < int.MaxValue)
		{
			return GetChunkHeader((int)size);
		}
		return new ArraySegment<byte>(Encoding.ASCII.GetBytes(size.ToString("X") + "\r\n"));
	}

	internal static ArraySegment<byte> GetChunkHeader(int size)
	{
		uint num = 4026531840u;
		byte[] array = new byte[10];
		int num2 = -1;
		int num3 = 0;
		while (num3 < 8)
		{
			if (num2 != -1 || (size & num) != 0L)
			{
				uint num4 = (uint)size >> 28;
				if (num4 < 10)
				{
					array[num3] = (byte)(num4 + 48);
				}
				else
				{
					array[num3] = (byte)(num4 - 10 + 65);
				}
				if (num2 == -1)
				{
					num2 = num3;
				}
			}
			num3++;
			size <<= 4;
		}
		array[8] = 13;
		array[9] = 10;
		return new ArraySegment<byte>(array, num2, array.Length - num2);
	}
}
