using System;
using Autodesk.Revit.UI;
using BimContour.Export.Revit.Services;

namespace BimContour.Export.Revit.ExternalEvents.ExportBySchedule;

internal class ExportByScheduleExternalEvent : IExternalEventHandler
{
	public void Execute(UIApplication app)
	{
		try
		{
			ExportByScheduleManager.Instance.StartExport(app);
		}
		catch (Exception)
		{
		}
	}

	public string GetName()
	{
		return "ExportByScheduleExternalEvent";
	}
}
