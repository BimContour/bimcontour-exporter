using System;
using System.IO;
using System.Text;
using Microsoft.Win32;
using NLog;

namespace BimContour.Export.Revit.Utils.ExportPdf;

internal static class MicrosoftPrintToPdfCustomSizeEnabler
{
	private static readonly ILogger Logger = LogManager.LogFactory.GetCurrentClassLogger();

	private const string PrinterRegistryBase = "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Print\\Printers\\";

	private const string GpdCustomSizeAnchor = "*DefaultOption: LETTER";

	private const string GpdCustomSizeBlock = "*Option: CUSTOMSIZE\r\n{\r\n*rcNameID: =USER_DEFINED_SIZE_DISPLAY\r\n*MinSize: PAIR(180000, 180000)\r\n*MaxSize: PAIR(30276000, 42804000)\r\n*MaxPrintableWidth: 30276000\r\n}";

	public static bool TryEnsureCustomSizeSupport(string printerName, out string errorMessage, out bool gpdPatched)
	{
		errorMessage = null;
		gpdPatched = false;
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Print\\Printers\\" + printerName);
			if (registryKey == null)
			{
				errorMessage = "Не найден раздел реестра принтера «" + printerName + "».";
				return false;
			}
			string text = registryKey.GetValue("PrintQueueV4DriverDirectory") as string;
			if (string.IsNullOrWhiteSpace(text))
			{
				errorMessage = "У принтера «" + printerName + "» нет PrintQueueV4DriverDirectory (не V4-драйвер).";
				return false;
			}
			using RegistryKey registryKey2 = registryKey.OpenSubKey("PrinterDriverData");
			string text2 = registryKey2?.GetValue("V4_Merged_ConfigFile_Name") as string;
			if (string.IsNullOrWhiteSpace(text2))
			{
				errorMessage = "У принтера «" + printerName + "» не найден V4_Merged_ConfigFile_Name.";
				return false;
			}
			string text3 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "System32", "spool", "V4Dirs", text);
			string text4 = Path.Combine(text3, text2);
			if (!File.Exists(text4))
			{
				errorMessage = "Не найден GPD-файл драйвера: " + text4;
				return false;
			}
			string text5 = File.ReadAllText(text4, Encoding.Default);
			if (text5.IndexOf("CUSTOMSIZE", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				Logger.Debug("[PDF_PRINT] CUSTOMSIZE уже включён для «{0}».", printerName);
				return true;
			}
			if (text5.IndexOf("*DefaultOption: LETTER", StringComparison.OrdinalIgnoreCase) < 0)
			{
				errorMessage = "В GPD принтера «" + printerName + "» не найдена строка «*DefaultOption: LETTER» для патча CUSTOMSIZE.";
				return false;
			}
			string contents = InsertAfterLine(text5, "*DefaultOption: LETTER", "*Option: CUSTOMSIZE\r\n{\r\n*rcNameID: =USER_DEFINED_SIZE_DISPLAY\r\n*MinSize: PAIR(180000, 180000)\r\n*MaxSize: PAIR(30276000, 42804000)\r\n*MaxPrintableWidth: 30276000\r\n}");
			File.WriteAllText(text4, contents, Encoding.Default);
			ClearDriverCache(text3);
			gpdPatched = true;
			Logger.Info("[PDF_PRINT] Включена поддержка CUSTOMSIZE для «{0}».", printerName);
			return true;
		}
		catch (UnauthorizedAccessException ex)
		{
			errorMessage = "Нет прав на изменение GPD драйвера «" + printerName + "». Запустите Revit от имени администратора. " + ex.Message + ex.StackTrace;
			return false;
		}
		catch (Exception ex2)
		{
			errorMessage = "Не удалось включить CUSTOMSIZE для «" + printerName + "»: " + ex2.Message + ex2.StackTrace;
			return false;
		}
	}

	private static string InsertAfterLine(string content, string anchorLine, string blockToInsert)
	{
		string[] array = content.Replace("\r\n", "\n").Split('\n');
		StringBuilder stringBuilder = new StringBuilder(content.Length + blockToInsert.Length + 16);
		string[] array2 = array;
		foreach (string text in array2)
		{
			stringBuilder.Append(text);
			stringBuilder.Append("\r\n");
			if (text.Trim().Equals(anchorLine, StringComparison.OrdinalIgnoreCase))
			{
				stringBuilder.Append(blockToInsert);
				stringBuilder.Append("\r\n");
			}
		}
		return stringBuilder.ToString();
	}

	private static void ClearDriverCache(string driverDirectory)
	{
		DeleteIfExists(Path.Combine(driverDirectory, "merged.gpd"));
		DeleteIfExists(Path.Combine(driverDirectory, "gpc.xml"));
		foreach (string item in Directory.EnumerateFiles(driverDirectory, "*.bud"))
		{
			DeleteIfExists(item);
		}
	}

	private static void DeleteIfExists(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch (Exception exception)
		{
			Logger.Warn(exception, "[PDF_PRINT] Не удалось удалить файл кэша драйвера {0}", path);
		}
	}
}
