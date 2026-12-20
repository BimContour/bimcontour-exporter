using System;
using System.Threading.Tasks;

namespace Revit.Async.Extensions;

internal static class TaskCompletionSourceExtensions
{
	public static TaskCompletionSource<TResult> Await<TSource, TResult>(this TaskCompletionSource<TResult> tcs, Task<TSource> source, Action<TSource, TaskCompletionSource<TResult>> onComplete)
	{
		source.ContinueWith((Task<TSource> task) =>
		{
			if (task.IsCompleted)
			{
				onComplete(task.Result, tcs);
			}
			else if (task.IsFaulted)
			{
				tcs.TrySetException(task.Exception ?? new Exception("Unknown Exception"));
			}
			else if (task.IsCanceled)
			{
				tcs.TrySetCanceled();
			}
		});
		return tcs;
	}

	public static TaskCompletionSource<TResult> Await<TSource, TResult>(this TaskCompletionSource<TResult> tcs, Task<TSource> source, Action<TSource> onComplete)
	{
		source.ContinueWith((Task<TSource> task) =>
		{
			if (task.IsCompleted)
			{
				onComplete(task.Result);
			}
			else if (task.IsFaulted)
			{
				tcs.TrySetException(task.Exception ?? new Exception("Unknown Exception"));
			}
			else if (task.IsCanceled)
			{
				tcs.TrySetCanceled();
			}
		});
		return tcs;
	}

	public static async void Await<TResult>(this TaskCompletionSource<TResult> tcs, Task<TResult> task)
	{
		try
		{
			TResult result = await task;
			if (task.IsCompleted)
			{
				tcs.TrySetResult(result);
			}
			if (task.IsCanceled)
			{
				tcs.TrySetCanceled();
			}
			if (task.IsFaulted)
			{
				tcs.TrySetException(task.Exception ?? new Exception("Unknown Exception"));
			}
		}
		catch (Exception exception)
		{
			tcs.TrySetException(exception);
		}
	}

	public static void Wait<TResult>(this TaskCompletionSource<TResult> tcs, Func<TResult> function)
	{
		try
		{
			TResult result = function();
			tcs.TrySetResult(result);
		}
		catch (Exception exception)
		{
			tcs.TrySetException(exception);
		}
	}
}
