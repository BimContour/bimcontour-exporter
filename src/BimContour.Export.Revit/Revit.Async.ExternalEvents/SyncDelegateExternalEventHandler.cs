using System;
using Autodesk.Revit.UI;

namespace Revit.Async.ExternalEvents;

internal class SyncDelegateExternalEventHandler<TResult> : SyncGenericExternalEventHandler<Func<UIApplication, TResult>, TResult>
{
	public override string GetName()
	{
		return "SyncDelegateExternalEventHandler";
	}

	protected override TResult Handle(UIApplication app, Func<UIApplication, TResult> parameter)
	{
		return parameter(app);
	}
}
