using System;
using Autodesk.Revit.UI;
using BimContour.Export.Revit.Services;

namespace BimContour.Export.Revit.ExternalEvents;

public class LoginExternalEvent : IExternalEventHandler
{
	public void Execute(UIApplication app)
	{
		AuthManager.Instance.IsLogged = true;
	}

	public string GetName()
	{
		throw new NotImplementedException();
	}
}
