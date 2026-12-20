using System.Threading.Tasks;

namespace System.Net.WebSockets;

internal static class CompatHelpers
{
	internal static readonly Task CompletedTask;

	static CompatHelpers()
	{
		TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
		taskCompletionSource.SetResult(null);
		CompletedTask = taskCompletionSource.Task;
	}

	public static Task FromException(Exception ex)
	{
		return FromException<object>(ex);
	}

	public static Task<T> FromException<T>(Exception ex)
	{
		TaskCompletionSource<T> taskCompletionSource = new TaskCompletionSource<T>();
		taskCompletionSource.SetException(ex);
		return taskCompletionSource.Task;
	}

	internal static T[] Empty<T>()
	{
		return new T[0];
	}
}
