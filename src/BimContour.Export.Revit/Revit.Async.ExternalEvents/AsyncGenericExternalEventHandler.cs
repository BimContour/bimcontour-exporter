using System.Threading.Tasks;
using Autodesk.Revit.UI;
using Revit.Async.Extensions;
using Revit.Async.Interfaces;

namespace Revit.Async.ExternalEvents;

internal abstract class AsyncGenericExternalEventHandler<TParameter, TResult> : GenericExternalEventHandler<TParameter, TResult>
{
	protected sealed override void Execute(UIApplication app, TParameter parameter, IExternalEventResultHandler<TResult> resultHandler)
	{
		resultHandler.Await(Handle(app, parameter), resultHandler.SetResult);
	}

	protected abstract Task<TResult> Handle(UIApplication app, TParameter parameter);
}
