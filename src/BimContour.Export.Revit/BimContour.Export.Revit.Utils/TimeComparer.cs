using System;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Windows;
using Microsoft.Win32;
using NLog;

namespace BimContour.Export.Revit.Utils;

public class TimeComparer
{
	private const string timeZoneKeyPath = "SYSTEM\\CurrentControlSet\\Services\\w32time\\Parameters";

	private const string autoTimeKey = "Type";

	private static Logger _logger;

	public static void CheckAutoSetTime(bool showMessage)
	{
		_logger = LogManager.LogFactory.GetCurrentClassLogger();
		CheckTimeProcceses();
		CheckTimeServices();
		CheckW32tmServicePeers();
		CheckW32tmServiceStatus();
		CheckRegistryKey(showMessage);
	}

	private static void CheckRegistryKey(bool showMessage)
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\w32time\\Parameters");
			if (registryKey != null)
			{
				object value = registryKey.GetValue("Type");
				if (value != null)
				{
					string stringValue = value.ToString();
					if (new string[3] { "NTP", "AllSync", "NT5DS" }.Any((string v) => string.Equals(stringValue, v, StringComparison.OrdinalIgnoreCase)))
					{
						_logger.Info($"TimeComparer: Время устанавливается автоматически. Значение ключа {value}.");
						return;
					}
					if (showMessage)
					{
						MessageBox.Show("Возможны проблемы с авторизацией, связанные с тем, что на Вашем компьютере настройка 'Устанавливать время автоматически' находится в позиции Выкл. Возможно установка настройки 'Устанавливать время автоматически' в Параметры -> Время и язык -> Дата и время в положение Вкл. поможет решить данную проблему.");
					}
					_logger.Info($"TimeComparer: Время устанавливается вручную. Значение ключа: {value}");
				}
				else
				{
					_logger.Info("TimeComparer: Значение ключа не найдено.");
				}
			}
			else
			{
				_logger.Info("Ключ реестра 'Type' в 'SYSTEM\\CurrentControlSet\\Services\\w32time\\Parameters' не найден.");
			}
		}
		catch (Exception arg)
		{
			_logger.Warn($"TimeComparer: Ошибка доступа к реестру: {arg}");
		}
	}

	private static void CheckW32tmServicePeers()
	{
		try
		{
			using Process process = Process.Start(new ProcessStartInfo
			{
				FileName = "w32tm",
				Arguments = "/query /peers",
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false,
				CreateNoWindow = true,
				StandardOutputEncoding = Encoding.GetEncoding(866),
				StandardErrorEncoding = Encoding.GetEncoding(866)
			});
			string text = process.StandardOutput.ReadToEnd();
			string text2 = process.StandardError.ReadToEnd();
			process.WaitForExit();
			if (!string.IsNullOrWhiteSpace(text2))
			{
				_logger.Error("TimeComparer: w32tm error: " + text2);
			}
			_logger.Info("TimeComparer: w32tm peers output:\n" + text);
		}
		catch (Exception arg)
		{
			_logger.Error($"TimeComparer: Ошибка при запуске w32tm: {arg}");
		}
	}

	private static void CheckW32tmServiceStatus()
	{
		try
		{
			using Process process = Process.Start(new ProcessStartInfo
			{
				FileName = "w32tm",
				Arguments = "/query /status",
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false,
				CreateNoWindow = true,
				StandardOutputEncoding = Encoding.GetEncoding(866),
				StandardErrorEncoding = Encoding.GetEncoding(866)
			});
			string text = process.StandardOutput.ReadToEnd();
			string text2 = process.StandardError.ReadToEnd();
			process.WaitForExit();
			if (!string.IsNullOrWhiteSpace(text2))
			{
				_logger.Error("TimeComparer: w32tm error: " + text2);
			}
			_logger.Info("TimeComparer: w32tm status output:\n" + text);
		}
		catch (Exception arg)
		{
			_logger.Error($"TimeComparer: Ошибка при запуске w32tm /query /status: {arg}");
		}
	}

	private static void CheckTimeServices()
	{
		try
		{
			ServiceController[] services = ServiceController.GetServices();
			foreach (ServiceController serviceController in services)
			{
				if (serviceController.ServiceName.ToLower().Contains("time") || (serviceController.DisplayName != null && (serviceController.DisplayName.ToLower().Contains("time") || serviceController.DisplayName.ToLower().Contains("врем"))))
				{
					_logger.Info($"TimeComparer: Service: Name: {serviceController.ServiceName}, Display Name: {serviceController.DisplayName}, Status: {serviceController.Status}");
				}
			}
		}
		catch (Exception arg)
		{
			_logger.Error($"TimeComparer: Ошибка при чтении служб: {arg}");
		}
	}

	private static void CheckTimeProcceses()
	{
		try
		{
			Process[] processes = Process.GetProcesses();
			foreach (Process process in processes)
			{
				if (process.ProcessName.ToLower().Contains("time") || process.ProcessName.ToLower().Contains("ntp") || process.ProcessName.ToLower().Contains("врем"))
				{
					_logger.Info($"TimeComparer: Process: {process.ProcessName}, Id: {process.Id}");
				}
			}
		}
		catch (Exception arg)
		{
			_logger.Error($"TimeComparer: Ошибка при чтении процессов: {arg}");
		}
	}
}
