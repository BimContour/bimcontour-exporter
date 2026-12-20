using System;
using System.IO;
using System.Linq;
using System.Text;
using BimContour.Export.Revit.Dtos.ExportBySchedule;
using BimContour.Export.Revit.Models.ExportBySchedule;
using Microsoft.Win32;
using Microsoft.Win32.TaskScheduler;

namespace BimContour.Export.Revit.Services;

public class TaskSchedulerHelper
{
	private const string _taskPrefix = "RevitAutoExportLauncher";

	private static int _revitVersion;

	public static void ProcessRevitAutoLaunchTask(int revitVersion)
	{
		Guid selectedCompanyId = SettingsStorage.Instance.Auth.SelectedCompanyId;
		Settings.Instance.TryReadSettings(revitVersion, selectedCompanyId);
		_revitVersion = revitVersion;
		if (Settings.Instance.ExportByScheduleIsActive)
		{
			DateTime? nextExportTime = GetNextExportTime();
			if (nextExportTime.HasValue)
			{
				if (TryGetExistRevitAutoLaunchTask() == null)
				{
					CreateRevitAutoLaunchTask(nextExportTime.Value.ToLocalTime());
				}
				else
				{
					UpdateRevitAutoLaunchTask(nextExportTime.Value.ToLocalTime());
				}
			}
			else
			{
				DeleteRevitAutoLaunchTask(revitVersion);
			}
		}
		else
		{
			DeleteRevitAutoLaunchTask(revitVersion);
		}
	}

	private static DateTime? GetNextExportTime()
	{
		return (from e in Settings.Instance.ExportEntities
			where e.IsExportActive && e.NextExportDateTime > DateTime.Now
			orderby e.NextExportDateTime
			select e.NextExportDateTime).FirstOrDefault();
	}

	private static void UpdateRevitAutoLaunchTask(DateTime nextExportTime)
	{
		using TaskService taskService = new TaskService();
		string taskName = GetTaskName();
		Task task = taskService.GetTask(taskName);
		task.Definition.Triggers.Clear();
		task.Definition.Triggers.Add(new TimeTrigger
		{
			StartBoundary = nextExportTime,
			Enabled = true
		});
		taskService.RootFolder.RegisterTaskDefinition(taskName, task.Definition, TaskCreation.Update, Environment.UserName, null, TaskLogonType.InteractiveToken);
	}

	private static string GetTaskName()
	{
		return string.Format("{0}_{1}", "RevitAutoExportLauncher", _revitVersion);
	}

	private static void CreateRevitAutoLaunchTask(DateTime nextExportTime)
	{
		using TaskService taskService = new TaskService();
		string taskName = GetTaskName();
		string text = CreateBatchScript();
		TaskDefinition taskDefinition = taskService.NewTask();
		taskDefinition.RegistrationInfo.Description = $"Revit Auto Export Launcher - Version {_revitVersion}";
		taskDefinition.Triggers.Add(new TimeTrigger
		{
			StartBoundary = nextExportTime,
			Enabled = true
		});
		taskDefinition.Actions.Add(new ExecAction("cmd.exe", "/c \"" + text + "\""));
		taskDefinition.Principal.UserId = Environment.UserName;
		taskDefinition.Principal.LogonType = TaskLogonType.InteractiveToken;
		taskDefinition.Principal.RunLevel = TaskRunLevel.LUA;
		taskDefinition.Settings.Enabled = true;
		taskDefinition.Settings.Hidden = false;
		taskDefinition.Settings.StartWhenAvailable = true;
		taskDefinition.Settings.AllowDemandStart = true;
		taskDefinition.Settings.ExecutionTimeLimit = TimeSpan.Zero;
		taskService.RootFolder.RegisterTaskDefinition(taskName, taskDefinition);
	}

	private static string CreateBatchScript()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "BimContour", "RevitAutoExport");
		Directory.CreateDirectory(text);
		string text2 = Path.Combine(text, $"launcher_{_revitVersion}.bat");
		string revitPathForVersion = GetRevitPathForVersion(_revitVersion);
		string contents = $"\n                @echo off\n                chcp 65001 > nul\n                echo [%date% %time%] Revit Auto Export Launcher v{_revitVersion} started...\n\n                echo Проверка процессов Revit...\n                tasklist | find /i \"Revit.exe\" > nul\n                if %errorlevel% == 0 (\n                    echo [%date% %time%] Revit уже запущен.\n                    goto :exit\n                )\n\n                tasklist | find /i \"RevitAPI\" > nul\n                if %errorlevel% == 0 (\n                    echo [%date% %time%] RevitAPI запущен.\n                    goto :exit\n                )\n\n                echo [%date% %time%] Revit не запущен. Запускаем Revit...\n                echo Путь к Revit: {revitPathForVersion}\n\n                :: Запускаем Revit\n                \"{revitPathForVersion}\"\n\n                echo [%date% %time%] Revit запущен.\n\n                :exit\n                echo [%date% %time%] Задача завершена.\n                ";
		File.WriteAllText(text2, contents, Encoding.UTF8);
		return text2;
	}

	private static Task TryGetExistRevitAutoLaunchTask()
	{
		using TaskService taskService = new TaskService();
		string taskName = GetTaskName();
		return taskService.GetTask(taskName);
	}

	private static void DeleteRevitAutoLaunchTask(int revitVersion)
	{
		using TaskService taskService = new TaskService();
		try
		{
			string taskName = GetTaskName();
			taskService.RootFolder.DeleteTask(taskName, exceptionOnNotExists: false);
		}
		catch
		{
		}
	}

	private static string GetRevitPathForVersion(int revitVersion)
	{
		string[] array = new string[2]
		{
			$"C:\\Program Files\\Autodesk\\Revit {revitVersion}\\Revit.exe",
			$"C:\\Program Files (x86)\\Autodesk\\Revit {revitVersion}\\Revit.exe"
		};
		foreach (string text in array)
		{
			if (File.Exists(text))
			{
				return text;
			}
		}
		try
		{
			string name = $"SOFTWARE\\Autodesk\\Revit\\{revitVersion}";
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(name);
			if (registryKey != null)
			{
				string text2 = registryKey.GetValue("InstallPath") as string;
				if (!string.IsNullOrEmpty(text2))
				{
					string text3 = Path.Combine(text2, "Revit.exe");
					if (File.Exists(text3))
					{
						return text3;
					}
				}
			}
		}
		catch
		{
		}
		throw new FileNotFoundException($"Revit {revitVersion} not found. Please check if Revit is installed.");
	}

	public static void DeleteAllRevitAutoLaunchTasks()
	{
		using TaskService taskService = new TaskService();
		Task[] array = taskService.FindAllTasks((Task t) => t.Name.StartsWith("RevitAutoExportLauncher"));
		foreach (Task task in array)
		{
			try
			{
				taskService.RootFolder.DeleteTask(task.Name, exceptionOnNotExists: false);
			}
			catch
			{
			}
		}
	}
}
