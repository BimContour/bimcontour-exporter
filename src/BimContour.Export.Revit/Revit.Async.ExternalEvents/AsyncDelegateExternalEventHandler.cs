using System;
using System.Threading.Tasks;
using Autodesk.Revit.UI;

namespace Revit.Async.ExternalEvents;

internal class AsyncDelegateExternalEventHandler<TResult> : AsyncGenericExternalEventHandler<Func<UIApplication, Task<TResult>>, TResult>
{
	public override string GetName()
	{
		return "AsyncDelegateExternalEventHandler";
	}

	protected override Task<TResult> Handle(UIApplication app, Func<UIApplication, Task<TResult>> parameter)
	{
		return parameter(app);
	}
}
