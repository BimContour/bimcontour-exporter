namespace BimContour.Export.Revit.Enums;

public enum ExportJobStatusValue
{
	Enqueued,
	Sent,
	Processing,
	Succeeded,
	Failed,
	WorkerNotFound,
	WorkerDisconnected,
	LinkExpired
}
