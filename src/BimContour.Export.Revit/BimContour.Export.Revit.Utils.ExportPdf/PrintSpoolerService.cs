using System;
using System.ServiceProcess;
using NLog;

namespace BimContour.Export.Revit.Utils.ExportPdf;

internal static class PrintSpoolerService
{
	private static readonly ILogger Logger = LogManager.LogFactory.GetCurrentClassLogger();

	private const string ServiceName = "Spooler";

	private static readonly TimeSpan ServiceWaitTimeout = TimeSpan.FromSeconds(30.0);

	public static bool TryRestart(out string errorMessage)
	{
		errorMessage = null;
		try
		{
			using ServiceController serviceController = new ServiceController("Spooler");
			if (serviceController.Status != ServiceControllerStatus.Stopped && serviceController.Status != ServiceControllerStatus.StopPending)
			{
				serviceController.Stop();
				serviceController.WaitForStatus(ServiceControllerStatus.Stopped, ServiceWaitTimeout);
			}
			serviceController.Start();
			serviceController.WaitForStatus(ServiceControllerStatus.Running, ServiceWaitTimeout);
			Logger.Info("[PDF_PRINT] Служба «Диспетчер печати» перезапущена.");
			return true;
		}
		catch (Exception ex)
		{
			errorMessage = ex.Message;
			Logger.Warn(ex, "[PDF_PRINT] Не удалось перезапустить службу «Диспетчер печати».");
			return false;
		}
	}
}
