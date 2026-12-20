using System;
using System.Threading.Tasks;
using Nito.AsyncEx.Synchronous;

namespace Nito.AsyncEx.Interop;

internal static class ApmAsyncFactory
{
	public static IAsyncResult ToBegin(Task task, AsyncCallback callback, object state)
	{
		TaskCompletionSource<object?> tcs = new TaskCompletionSource<object>(state, TaskCreationOptions.RunContinuationsAsynchronously);
		SynchronizationContextSwitcher.NoContext(() =>
		{
			CompleteAsync(task, callback, tcs);
		});
		return tcs.Task;
	}

	private static async void CompleteAsync(Task task, AsyncCallback callback, TaskCompletionSource<object?> tcs)
	{
		try
		{
			await task.ConfigureAwait(continueOnCapturedContext: false);
			tcs.TrySetResult(null);
		}
		catch (OperationCanceledException ex)
		{
			tcs.TrySetCanceled(ex.CancellationToken);
		}
		catch (Exception exception)
		{
			tcs.TrySetException(exception);
		}
		finally
		{
			callback?.Invoke(tcs.Task);
		}
	}

	public static void ToEnd(IAsyncResult asyncResult)
	{
		((Task)asyncResult).WaitAndUnwrapException();
	}

	public static IAsyncResult ToBegin<TResult>(Task<TResult> task, AsyncCallback callback, object state)
	{
		TaskCompletionSource<TResult> tcs = new TaskCompletionSource<TResult>(state, TaskCreationOptions.RunContinuationsAsynchronously);
		SynchronizationContextSwitcher.NoContext(() =>
		{
			CompleteAsync(task, callback, tcs);
		});
		return tcs.Task;
	}

	private static async void CompleteAsync<TResult>(Task<TResult> task, AsyncCallback callback, TaskCompletionSource<TResult> tcs)
	{
		try
		{
			tcs.TrySetResult(await task.ConfigureAwait(continueOnCapturedContext: false));
		}
		catch (OperationCanceledException ex)
		{
			tcs.TrySetCanceled(ex.CancellationToken);
		}
		catch (Exception exception)
		{
			tcs.TrySetException(exception);
		}
		finally
		{
			callback?.Invoke(tcs.Task);
		}
	}

	public static TResult ToEnd<TResult>(IAsyncResult asyncResult)
	{
		return ((Task<TResult>)asyncResult).WaitAndUnwrapException();
	}
}
