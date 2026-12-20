using Autodesk.Revit.UI;
using Revit.Async.Extensions;
using Revit.Async.Interfaces;

namespace Revit.Async.ExternalEvents;

public abstract class SyncGenericExternalEventHandler<TParameter, TResult> : GenericExternalEventHandler<TParameter, TResult>
{
	protected sealed override void Execute(UIApplication app, TParameter parameter, IExternalEventResultHandler<TResult> resultHandler)
	{
		resultHandler.Wait(() => Handle(app, parameter));
	}

	protected abstract TResult Handle(UIApplication app, TParameter parameter);
}
