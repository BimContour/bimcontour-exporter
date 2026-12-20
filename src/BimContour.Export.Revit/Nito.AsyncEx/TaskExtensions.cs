using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Nito.AsyncEx;

internal static class TaskExtensions
{
	private static Func<object?> NullResultFunc { get; } = () => (object?)null;

	public static Task WaitAsync(this Task @this, CancellationToken cancellationToken)
	{
		if (@this == null)
		{
			throw new ArgumentNullException("this");
		}
		if (!cancellationToken.CanBeCanceled)
		{
			return @this;
		}
		if (cancellationToken.IsCancellationRequested)
		{
			return Task.FromCanceled(cancellationToken);
		}
		return DoWaitAsync(@this, cancellationToken);
	}

	private static async Task DoWaitAsync(Task task, CancellationToken cancellationToken)
	{
		using CancellationTokenTaskSource<object> cancelTaskSource = new CancellationTokenTaskSource<object>(cancellationToken);
		await (await Task.WhenAny(task, cancelTaskSource.Task).ConfigureAwait(continueOnCapturedContext: false)).ConfigureAwait(continueOnCapturedContext: false);
	}

	public static Task<TResult> WaitAsync<TResult>(this Task<TResult> @this, CancellationToken cancellationToken)
	{
		if (@this == null)
		{
			throw new ArgumentNullException("this");
		}
		if (!cancellationToken.CanBeCanceled)
		{
			return @this;
		}
		if (cancellationToken.IsCancellationRequested)
		{
			return Task.FromCanceled<TResult>(cancellationToken);
		}
		return DoWaitAsync(@this, cancellationToken);
	}

	private static async Task<TResult> DoWaitAsync<TResult>(Task<TResult> task, CancellationToken cancellationToken)
	{
		using CancellationTokenTaskSource<TResult> cancelTaskSource = new CancellationTokenTaskSource<TResult>(cancellationToken);
		return await (await Task.WhenAny<TResult>(task, cancelTaskSource.Task).ConfigureAwait(continueOnCapturedContext: false)).ConfigureAwait(continueOnCapturedContext: false);
	}

	public static Task<Task> WhenAny(this IEnumerable<Task> @this, CancellationToken cancellationToken)
	{
		if (@this == null)
		{
			throw new ArgumentNullException("this");
		}
		return Task.WhenAny(@this).WaitAsync(cancellationToken);
	}

	public static Task<Task> WhenAny(this IEnumerable<Task> @this)
	{
		if (@this == null)
		{
			throw new ArgumentNullException("this");
		}
		return Task.WhenAny(@this);
	}

	public static Task<Task<TResult>> WhenAny<TResult>(this IEnumerable<Task<TResult>> @this, CancellationToken cancellationToken)
	{
		if (@this == null)
		{
			throw new ArgumentNullException("this");
		}
		return Task.WhenAny(@this).WaitAsync(cancellationToken);
	}

	public static Task<Task<TResult>> WhenAny<TResult>(this IEnumerable<Task<TResult>> @this)
	{
		if (@this == null)
		{
			throw new ArgumentNullException("this");
		}
		return Task.WhenAny(@this);
	}

	public static Task WhenAll(this IEnumerable<Task> @this)
	{
		if (@this == null)
		{
			throw new ArgumentNullException("this");
		}
		return Task.WhenAll(@this);
	}

	public static Task<TResult[]> WhenAll<TResult>(this IEnumerable<Task<TResult>> @this)
	{
		if (@this == null)
		{
			throw new ArgumentNullException("this");
		}
		return Task.WhenAll(@this);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public static async void Ignore(this Task @this)
	{
		if (@this == null)
		{
			throw new ArgumentNullException("this");
		}
		try
		{
			await @this.ConfigureAwait(continueOnCapturedContext: false);
		}
		catch
		{
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public static async void Ignore<T>(this Task<T> @this)
	{
		if (@this == null)
		{
			throw new ArgumentNullException("this");
		}
		try
		{
			await @this.ConfigureAwait(continueOnCapturedContext: false);
		}
		catch
		{
		}
	}

	public static List<Task<T>> OrderByCompletion<T>(this IEnumerable<Task<T>> @this)
	{
		if (@this == null)
		{
			throw new ArgumentNullException("this");
		}
		Task<T>[] array = @this.ToArray();
		int num = array.Length;
		TaskCompletionSource<T>[] tcs = new TaskCompletionSource<T>[num];
		List<Task<T>> list = new List<Task<T>>(num);
		int lastIndex = -1;
		Action<Task<T>> continuationAction = (Task<T> task) =>
		{
			int num3 = Interlocked.Increment(ref lastIndex);
			tcs[num3].TryCompleteFromCompletedTask(task);
		};
		for (int num2 = 0; num2 != num; num2++)
		{
			tcs[num2] = new TaskCompletionSource<T>();
			list.Add(tcs[num2].Task);
			array[num2].ContinueWith(continuationAction, CancellationToken.None, TaskContinuationOptions.DenyChildAttach | TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
		}
		return list;
	}

	public static List<Task> OrderByCompletion(this IEnumerable<Task> @this)
	{
		if (@this == null)
		{
			throw new ArgumentNullException("this");
		}
		Task[] array = @this.ToArray();
		int num = array.Length;
		TaskCompletionSource<object?>[] tcs = new TaskCompletionSource<object>[num];
		List<Task> list = new List<Task>(num);
		int lastIndex = -1;
		Action<Task> continuationAction = (Task task) =>
		{
			int num3 = Interlocked.Increment(ref lastIndex);
			tcs[num3].TryCompleteFromCompletedTask(task, NullResultFunc);
		};
		for (int num2 = 0; num2 != num; num2++)
		{
			tcs[num2] = new TaskCompletionSource<object>();
			list.Add(tcs[num2].Task);
			array[num2].ContinueWith(continuationAction, CancellationToken.None, TaskContinuationOptions.DenyChildAttach | TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
		}
		return list;
	}
}
