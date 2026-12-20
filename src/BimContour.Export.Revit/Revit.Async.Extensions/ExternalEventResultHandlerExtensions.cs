using System;
using System.Threading.Tasks;
using Revit.Async.Interfaces;

namespace Revit.Async.Extensions;

internal static class ExternalEventResultHandlerExtensions
{
	public static IExternalEventResultHandler<TResult> Await<TSource, TResult>(this IExternalEventResultHandler<TResult> resultHandler, Task<TSource> source, Action<TSource, IExternalEventResultHandler<TResult>> onComplete)
	{
		source.ContinueWith((Task<TSource> task) =>
		{
			if (task.IsCompleted)
			{
				onComplete(task.Result, resultHandler);
			}
			else if (task.IsFaulted)
			{
				resultHandler.ThrowException(task.Exception ?? new Exception("Unknown Exception"));
			}
			else if (task.IsCanceled)
			{
				resultHandler.Cancel();
			}
		});
		return resultHandler;
	}

	public static IExternalEventResultHandler<TResult> Await<TSource, TResult>(this IExternalEventResultHandler<TResult> resultHandler, Task<TSource> source, Action<TSource> onComplete)
	{
		source.ContinueWith((Task<TSource> task) =>
		{
			if (task.IsCompleted)
			{
				onComplete(task.Result);
			}
			else if (task.IsFaulted)
			{
				resultHandler.ThrowException(task.Exception ?? new Exception("Unknown Exception"));
			}
			else if (task.IsCanceled)
			{
				resultHandler.Cancel();
			}
		});
		return resultHandler;
	}

	public static async void Await<TResult>(this IExternalEventResultHandler<TResult> resultHandler, Task<TResult> task)
	{
		try
		{
			TResult result = await task;
			if (task.IsCompleted)
			{
				resultHandler.SetResult(result);
			}
			if (task.IsCanceled)
			{
				resultHandler.Cancel();
			}
			if (task.IsFaulted)
			{
				resultHandler.ThrowException(task.Exception ?? new Exception("Unknown Exception"));
			}
		}
		catch (Exception exception)
		{
			resultHandler.ThrowException(exception);
		}
	}

	public static void Wait<TResult>(this IExternalEventResultHandler<TResult> resultHandler, Func<TResult> function)
	{
		try
		{
			TResult result = function();
			resultHandler.SetResult(result);
		}
		catch (Exception exception)
		{
			resultHandler.ThrowException(exception);
		}
	}
}
