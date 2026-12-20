using System;
using System.Threading;
using System.Threading.Tasks;

namespace Nito.AsyncEx;

internal static class SynchronizationContextExtensions
{
	public static void Send(this SynchronizationContext @this, Action action)
	{
		if (@this == null)
		{
			throw new ArgumentNullException("this");
		}
		@this.Send((object state) =>
		{
			((Action)state)();
		}, action);
	}

	public static T Send<T>(this SynchronizationContext @this, Func<T> action)
	{
		if (@this == null)
		{
			throw new ArgumentNullException("this");
		}
		T result = default;
		@this.Send((object state) =>
		{
			result = ((Func<T>)state)();
		}, action);
		return result;
	}

	public static Task PostAsync(this SynchronizationContext @this, Action action)
	{
		if (@this == null)
		{
			throw new ArgumentNullException("this");
		}
		TaskCompletionSource<object?> tcs = TaskCompletionSourceExtensions.CreateAsyncTaskSource<object>();
		@this.Post((object state) =>
		{
			try
			{
				((Action)state)();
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
		}, action);
		return tcs.Task;
	}

	public static Task<T> PostAsync<T>(this SynchronizationContext @this, Func<T> action)
	{
		if (@this == null)
		{
			throw new ArgumentNullException("this");
		}
		TaskCompletionSource<T> tcs = TaskCompletionSourceExtensions.CreateAsyncTaskSource<T>();
		@this.Post((object state) =>
		{
			try
			{
				tcs.SetResult(((Func<T>)state)());
			}
			catch (OperationCanceledException ex)
			{
				tcs.TrySetCanceled(ex.CancellationToken);
			}
			catch (Exception exception)
			{
				tcs.TrySetException(exception);
			}
		}, action);
		return tcs.Task;
	}

	public static Task PostAsync(this SynchronizationContext @this, Func<Task> action)
	{
		if (@this == null)
		{
			throw new ArgumentNullException("this");
		}
		TaskCompletionSource<object?> tcs = TaskCompletionSourceExtensions.CreateAsyncTaskSource<object>();
		@this.Post(async (object state) =>
		{
			try
			{
				await ((Func<Task>)state)().ConfigureAwait(continueOnCapturedContext: false);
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
		}, action);
		return tcs.Task;
	}

	public static Task<T> PostAsync<T>(this SynchronizationContext @this, Func<Task<T>> action)
	{
		if (@this == null)
		{
			throw new ArgumentNullException("this");
		}
		TaskCompletionSource<T> tcs = TaskCompletionSourceExtensions.CreateAsyncTaskSource<T>();
		@this.Post(async (object state) =>
		{
			try
			{
				TaskCompletionSource<T> taskCompletionSource = tcs;
				taskCompletionSource.SetResult(await ((Func<Task<T>>)state)().ConfigureAwait(continueOnCapturedContext: false));
			}
			catch (OperationCanceledException ex)
			{
				tcs.TrySetCanceled(ex.CancellationToken);
			}
			catch (Exception exception)
			{
				tcs.TrySetException(exception);
			}
		}, action);
		return tcs.Task;
	}
}
