using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace CommunityToolkit.Mvvm.ComponentModel.__Internals;

[EditorBrowsable(EditorBrowsableState.Never)]
[Obsolete("This type is not intended to be used directly by user code")]
internal static class __TaskExtensions
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("This type is not intended to be called directly by user code")]
	public readonly struct TaskAwaitableWithoutEndValidation(Task task)
	{
		public readonly struct Awaiter(Task task) : ICriticalNotifyCompletion, INotifyCompletion
		{
			private readonly TaskAwaiter taskAwaiter = task.GetAwaiter();

			public bool IsCompleted
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				get
				{
					return taskAwaiter.IsCompleted;
				}
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void GetResult()
			{
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void OnCompleted(Action continuation)
			{
				taskAwaiter.OnCompleted(continuation);
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void UnsafeOnCompleted(Action continuation)
			{
				taskAwaiter.UnsafeOnCompleted(continuation);
			}
		}

		private readonly Task task = task;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Awaiter GetAwaiter()
		{
			return new Awaiter(task);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("This method is not intended to be called directly by user code")]
	public static TaskAwaitableWithoutEndValidation GetAwaitableWithoutEndValidation(this Task task)
	{
		return new TaskAwaitableWithoutEndValidation(task);
	}
}
