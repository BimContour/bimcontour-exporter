using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Nito.AsyncEx;

internal readonly struct AwaitableDisposable<T> where T : IDisposable
{
	private readonly Task<T> _task;

	public AwaitableDisposable(Task<T> task)
	{
		if (task == null)
		{
			throw new ArgumentNullException("task");
		}
		_task = task;
	}

	public Task<T> AsTask()
	{
		return _task;
	}

	public static implicit operator Task<T>(AwaitableDisposable<T> source)
	{
		return source.AsTask();
	}

	public TaskAwaiter<T> GetAwaiter()
	{
		return _task.GetAwaiter();
	}

	public ConfiguredTaskAwaitable<T> ConfigureAwait(bool continueOnCapturedContext)
	{
		return _task.ConfigureAwait(continueOnCapturedContext);
	}
}
