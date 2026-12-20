using System;
using System.Threading.Tasks;
using Revit.Async.Interfaces;

namespace Revit.Async.Entities;

internal class DefaultParameterAndResultHandlerPair<TParameter, TResult> : IExternalEventResultHandler<TResult>
{
	public TParameter Parameter { get; }

	private TaskCompletionSource<TResult> TaskCompletionSource { get; }

	public DefaultParameterAndResultHandlerPair(TParameter parameter, TaskCompletionSource<TResult> taskCompletionSource)
	{
		Parameter = parameter;
		TaskCompletionSource = taskCompletionSource;
	}

	public void Cancel()
	{
		TaskCompletionSource.TrySetCanceled();
	}

	public void SetResult(TResult result)
	{
		TaskCompletionSource.TrySetResult(result);
	}

	public void ThrowException(Exception exception)
	{
		TaskCompletionSource.TrySetException(exception);
	}
}
