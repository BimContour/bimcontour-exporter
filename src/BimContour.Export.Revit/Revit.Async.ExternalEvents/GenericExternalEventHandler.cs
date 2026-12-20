using System.Collections.Concurrent;
using System.Threading.Tasks;
using Autodesk.Revit.UI;
using Revit.Async.Entities;
using Revit.Async.Interfaces;

namespace Revit.Async.ExternalEvents;

public abstract class GenericExternalEventHandler<TParameter, TResult> : IGenericExternalEventHandler<TParameter, TResult>, IExternalEventHandler
{
	private ConcurrentQueue<DefaultParameterAndResultHandlerPair<TParameter, TResult>> _parameterQueue;

	private ConcurrentQueue<DefaultParameterAndResultHandlerPair<TParameter, TResult>> ParameterQueue => _parameterQueue ?? (_parameterQueue = new ConcurrentQueue<DefaultParameterAndResultHandlerPair<TParameter, TResult>>());

	public void Execute(UIApplication app)
	{
		if (ParameterQueue.TryDequeue(out var result))
		{
			Execute(app, result.Parameter, result);
		}
	}

	public abstract string GetName();

	public Task<TResult> Prepare(TParameter parameter)
	{
		TaskCompletionSource<TResult> taskCompletionSource = new TaskCompletionSource<TResult>();
		DefaultParameterAndResultHandlerPair<TParameter, TResult> item = new DefaultParameterAndResultHandlerPair<TParameter, TResult>(parameter, taskCompletionSource);
		ParameterQueue.Enqueue(item);
		return taskCompletionSource.Task;
	}

	protected abstract void Execute(UIApplication app, TParameter parameter, IExternalEventResultHandler<TResult> resultHandler);
}
