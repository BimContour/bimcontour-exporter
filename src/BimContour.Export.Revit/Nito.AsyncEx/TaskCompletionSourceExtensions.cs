using System;
using System.Threading;
using System.Threading.Tasks;
using Nito.AsyncEx.Synchronous;

namespace Nito.AsyncEx;

internal static class TaskCompletionSourceExtensions
{
	public static bool TryCompleteFromCompletedTask<TResult, TSourceResult>(this TaskCompletionSource<TResult> @this, Task<TSourceResult> task) where TSourceResult : TResult
	{
		if (@this == null)
		{
			throw new ArgumentNullException("this");
		}
		if (task == null)
		{
			throw new ArgumentNullException("task");
		}
		if (task.IsFaulted)
		{
			return @this.TrySetException(task.Exception.InnerExceptions);
		}
		if (task.IsCanceled)
		{
			try
			{
				task.WaitAndUnwrapException();
			}
			catch (OperationCanceledException ex)
			{
				CancellationToken cancellationToken = ex.CancellationToken;
				return cancellationToken.IsCancellationRequested ? @this.TrySetCanceled(cancellationToken) : @this.TrySetCanceled();
			}
		}
		return @this.TrySetResult((TResult)(object)task.Result);
	}

	public static bool TryCompleteFromCompletedTask<TResult>(this TaskCompletionSource<TResult> @this, Task task, Func<TResult> resultFunc)
	{
		if (@this == null)
		{
			throw new ArgumentNullException("this");
		}
		if (task == null)
		{
			throw new ArgumentNullException("task");
		}
		if (resultFunc == null)
		{
			throw new ArgumentNullException("resultFunc");
		}
		if (task.IsFaulted)
		{
			return @this.TrySetException(task.Exception.InnerExceptions);
		}
		if (task.IsCanceled)
		{
			try
			{
				task.WaitAndUnwrapException();
			}
			catch (OperationCanceledException ex)
			{
				CancellationToken cancellationToken = ex.CancellationToken;
				return cancellationToken.IsCancellationRequested ? @this.TrySetCanceled(cancellationToken) : @this.TrySetCanceled();
			}
		}
		return @this.TrySetResult(resultFunc());
	}

	public static TaskCompletionSource<TResult> CreateAsyncTaskSource<TResult>()
	{
		return new TaskCompletionSource<TResult>(TaskCreationOptions.RunContinuationsAsynchronously);
	}
}
