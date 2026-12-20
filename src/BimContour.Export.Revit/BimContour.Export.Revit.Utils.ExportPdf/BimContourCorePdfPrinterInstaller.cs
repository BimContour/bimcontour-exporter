using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using NLog;

namespace BimContour.Export.Revit.Utils.ExportPdf;

internal static class BimContourCorePdfPrinterInstaller
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct PortInfo1
	{
		public string pName;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct PrinterDefaults
	{
		public string pDatatype;

		public IntPtr pDevMode;

		public int DesiredAccess;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct PrinterInfo2
	{
		public string pServerName;

		public string pPrinterName;

		public string pShareName;

		public string pPortName;

		public string pDriverName;

		public string pComment;

		public string pLocation;

		public IntPtr pDevMode;

		public string pSepFile;

		public string pPrintProcessor;

		public string pDatatype;

		public string pParameters;

		public IntPtr pSecurityDescriptor;

		public uint Attributes;

		public uint Priority;

		public uint DefaultPriority;

		public uint StartTime;

		public uint UntilTime;

		public uint Status;

		public uint cJobs;

		public uint AveragePPM;
	}

	private struct DriverInfo2Native
	{
		public uint cVersion;

		public IntPtr pName;

		public IntPtr pEnvironment;

		public IntPtr pDriverPath;

		public IntPtr pDataFile;

		public IntPtr pConfigFile;
	}

	private static readonly ILogger Logger = LogManager.LogFactory.GetCurrentClassLogger();

	private const string LocalPortMonitor = ",XcvMonitor Local Port";

	private const string LocalPortMonitorName = "Local Port";

	private const string PrintProcessor = "winprint";

	private const string DataType = "RAW";

	private const int ServerAccessAdminister = 1;

	private const int PrinterAccessAdminister = 4;

	private const uint PrinterAttributeLocal = 64u;

	private const int ErrorAlreadyExists = 183;

	public static bool TryEnsure(string printerName, string portFilePath, out string errorMessage)
	{
		errorMessage = null;
		Directory.CreateDirectory(Path.GetDirectoryName(portFilePath));
		if (!PrinterExists(printerName))
		{
			if (!TryAddPortViaXcv(portFilePath, out errorMessage))
			{
				return false;
			}
			if (!TryFindMicrosoftPrintToPdfDriver(out var driverName, out errorMessage))
			{
				return false;
			}
			return TryAddPrinter(printerName, portFilePath, driverName, out errorMessage);
		}
		if (TryGetPrinterPort(printerName, out var portName) && string.Equals(NormalizePath(portName), portFilePath, StringComparison.OrdinalIgnoreCase))
		{
			Logger.Debug("[PDF_PRINT] Принтер «{0}» уже настроен с портом «{1}», ничего не делаем.", printerName, portFilePath);
			return true;
		}
		if (!TryAddPortViaXcv(portFilePath, out errorMessage))
		{
			return false;
		}
		return TrySetPrinterPort(printerName, portFilePath, out errorMessage);
	}

	private static bool TryAddPortViaXcv(string portName, out string errorMessage)
	{
		errorMessage = null;
		PrinterDefaults pDefault = new PrinterDefaults
		{
			pDatatype = null,
			pDevMode = IntPtr.Zero,
			DesiredAccess = 1
		};
		if (!OpenPrinter(",XcvMonitor Local Port", out var phPrinter, ref pDefault))
		{
			errorMessage = BuildWin32Error("Не удалось открыть монитор локальных портов");
			return false;
		}
		try
		{
			string s = portName + "\0";
			byte[] bytes = Encoding.Unicode.GetBytes(s);
			IntPtr intPtr = Marshal.AllocHGlobal(bytes.Length);
			try
			{
				Marshal.Copy(bytes, 0, intPtr, bytes.Length);
				if (!XcvData(phPrinter, "AddPort", intPtr, (uint)bytes.Length, IntPtr.Zero, 0u, out var _, out var pwdStatus))
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					if (lastWin32Error != 183 && pwdStatus != 183)
					{
						errorMessage = BuildWin32Error("Не удалось создать порт «" + portName + "»", lastWin32Error, pwdStatus);
						return false;
					}
				}
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}
		finally
		{
			ClosePrinter(phPrinter);
		}
		Logger.Info("[PDF_PRINT] Локальный порт «{0}» готов.", portName);
		return true;
	}

	private static bool TryAddPrinter(string printerName, string portName, string driverName, out string errorMessage)
	{
		errorMessage = null;
		PrinterInfo2 pPrinter = new PrinterInfo2
		{
			pServerName = null,
			pPrinterName = printerName,
			pShareName = null,
			pPortName = portName,
			pDriverName = driverName,
			pComment = "BimContourCore Revit PDF export",
			pLocation = null,
			pDevMode = IntPtr.Zero,
			pSepFile = null,
			pPrintProcessor = "winprint",
			pDatatype = "RAW",
			pParameters = null,
			pSecurityDescriptor = IntPtr.Zero,
			Attributes = 64u,
			Priority = 1u,
			DefaultPriority = 1u,
			StartTime = 0u,
			UntilTime = 0u,
			Status = 0u,
			cJobs = 0u,
			AveragePPM = 0u
		};
		if (AddPrinter(null, 2, ref pPrinter) == IntPtr.Zero)
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			if (lastWin32Error == 183)
			{
				return TrySetPrinterPort(printerName, portName, out errorMessage);
			}
			errorMessage = BuildWin32Error("Не удалось создать принтер «" + printerName + "»", lastWin32Error);
			return false;
		}
		Logger.Info("[PDF_PRINT] Создан принтер «{0}» (драйвер «{1}», порт «{2}»).", printerName, driverName, portName);
		return true;
	}

	private static bool TrySetPrinterPort(string printerName, string portName, out string errorMessage)
	{
		errorMessage = null;
		PrinterDefaults pDefault = new PrinterDefaults
		{
			pDatatype = null,
			pDevMode = IntPtr.Zero,
			DesiredAccess = 4
		};
		if (!OpenPrinter(printerName, out var phPrinter, ref pDefault))
		{
			errorMessage = BuildWin32Error("Не удалось открыть принтер «" + printerName + "»");
			return false;
		}
		try
		{
			GetPrinter(phPrinter, 2, IntPtr.Zero, 0u, out var pcbNeeded);
			if (pcbNeeded == 0)
			{
				errorMessage = BuildWin32Error("Не удалось прочитать настройки принтера «" + printerName + "»");
				return false;
			}
			IntPtr intPtr = Marshal.AllocHGlobal((int)pcbNeeded);
			try
			{
				if (!GetPrinter(phPrinter, 2, intPtr, pcbNeeded, out pcbNeeded))
				{
					errorMessage = BuildWin32Error("Не удалось прочитать настройки принтера «" + printerName + "»");
					return false;
				}
				PrinterInfo2 pPrinter = Marshal.PtrToStructure<PrinterInfo2>(intPtr);
				pPrinter.pPortName = portName;
				if (!SetPrinter(phPrinter, 2, ref pPrinter, 0))
				{
					errorMessage = BuildWin32Error("Не удалось назначить порт «" + portName + "» принтеру «" + printerName + "»");
					return false;
				}
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}
		finally
		{
			ClosePrinter(phPrinter);
		}
		Logger.Info("[PDF_PRINT] Принтеру «{0}» назначен порт «{1}».", printerName, portName);
		return true;
	}

	private static bool TryFindMicrosoftPrintToPdfDriver(out string driverName, out string errorMessage)
	{
		driverName = null;
		errorMessage = null;
		EnumPrinterDrivers(null, null, 2, IntPtr.Zero, 0, out var pcbNeeded, out var pcReturned);
		if (pcbNeeded <= 0)
		{
			errorMessage = "В системе не найдены драйверы печати.";
			return false;
		}
		IntPtr intPtr = Marshal.AllocHGlobal(pcbNeeded);
		try
		{
			if (!EnumPrinterDrivers(null, null, 2, intPtr, pcbNeeded, out pcReturned, out var pcReturned2))
			{
				errorMessage = BuildWin32Error("Не удалось получить список драйверов печати");
				return false;
			}
			int offset = Marshal.SizeOf<DriverInfo2Native>();
			IntPtr intPtr2 = intPtr;
			for (int i = 0; i < pcReturned2; i++)
			{
				string text = Marshal.PtrToStringUni(Marshal.PtrToStructure<DriverInfo2Native>(intPtr2).pName);
				if (!string.IsNullOrWhiteSpace(text) && text.IndexOf("Microsoft", StringComparison.OrdinalIgnoreCase) >= 0 && text.IndexOf("PDF", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					driverName = text;
					return true;
				}
				intPtr2 = IntPtr.Add(intPtr2, offset);
			}
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
		errorMessage = "Не найден драйвер «Microsoft Print To PDF». Включите компонент Windows «Microsoft Print to PDF» в параметрах системы.";
		return false;
	}

	private static bool PrinterExists(string printerName)
	{
		PrinterDefaults pDefault = new PrinterDefaults
		{
			pDatatype = null,
			pDevMode = IntPtr.Zero,
			DesiredAccess = 0
		};
		if (!OpenPrinter(printerName, out var phPrinter, ref pDefault))
		{
			return false;
		}
		ClosePrinter(phPrinter);
		return true;
	}

	private static bool TryGetPrinterPort(string printerName, out string portName)
	{
		portName = null;
		PrinterDefaults pDefault = new PrinterDefaults
		{
			pDatatype = null,
			pDevMode = IntPtr.Zero,
			DesiredAccess = 0
		};
		if (!OpenPrinter(printerName, out var phPrinter, ref pDefault))
		{
			return false;
		}
		try
		{
			GetPrinter(phPrinter, 2, IntPtr.Zero, 0u, out var pcbNeeded);
			if (pcbNeeded == 0)
			{
				return false;
			}
			IntPtr intPtr = Marshal.AllocHGlobal((int)pcbNeeded);
			try
			{
				if (!GetPrinter(phPrinter, 2, intPtr, pcbNeeded, out pcbNeeded))
				{
					return false;
				}
				portName = Marshal.PtrToStructure<PrinterInfo2>(intPtr).pPortName;
				return !string.IsNullOrWhiteSpace(portName);
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}
		finally
		{
			ClosePrinter(phPrinter);
		}
	}

	private static string NormalizePath(string path)
	{
		if (!string.IsNullOrWhiteSpace(path))
		{
			return Path.GetFullPath(path.Trim());
		}
		return path;
	}

	private static string BuildWin32Error(string prefix, int win32 = 0, uint xcvStatus = 0u)
	{
		if (win32 == 0)
		{
			win32 = Marshal.GetLastWin32Error();
		}
		if (win32 == 0 && xcvStatus == 0)
		{
			return prefix;
		}
		if (xcvStatus != 0 && win32 == 0)
		{
			win32 = (int)xcvStatus;
		}
		return $"{prefix}. Win32 error {win32}: {new Win32Exception(win32).Message}";
	}

	[DllImport("winspool.drv", CharSet = CharSet.Unicode, EntryPoint = "AddPortExW", SetLastError = true)]
	private static extern bool AddPortEx(string pName, uint level, ref PortInfo1 pPortInfo, string pMonitorName);

	[DllImport("winspool.drv", CharSet = CharSet.Unicode, EntryPoint = "OpenPrinterW", SetLastError = true)]
	private static extern bool OpenPrinter(string pPrinterName, out IntPtr phPrinter, ref PrinterDefaults pDefault);

	[DllImport("winspool.drv", SetLastError = true)]
	private static extern bool ClosePrinter(IntPtr hPrinter);

	[DllImport("winspool.drv", CharSet = CharSet.Unicode, EntryPoint = "XcvDataW", SetLastError = true)]
	private static extern bool XcvData(IntPtr hXcv, [MarshalAs(UnmanagedType.LPWStr)] string pszDataName, IntPtr pInputData, uint cbInputData, IntPtr pOutputData, uint cbOutputData, out uint pcbOutputNeeded, out uint pwdStatus);

	[DllImport("winspool.drv", CharSet = CharSet.Unicode, EntryPoint = "AddPrinterW", SetLastError = true)]
	private static extern IntPtr AddPrinter(string pName, int level, ref PrinterInfo2 pPrinter);

	[DllImport("winspool.drv", CharSet = CharSet.Unicode, EntryPoint = "SetPrinterW", SetLastError = true)]
	private static extern bool SetPrinter(IntPtr hPrinter, int level, ref PrinterInfo2 pPrinter, int command);

	[DllImport("winspool.drv", CharSet = CharSet.Unicode, EntryPoint = "GetPrinterW", SetLastError = true)]
	private static extern bool GetPrinter(IntPtr hPrinter, int level, IntPtr pPrinter, uint cbBuf, out uint pcbNeeded);

	[DllImport("winspool.drv", CharSet = CharSet.Unicode, EntryPoint = "EnumPrinterDriversW", SetLastError = true)]
	private static extern bool EnumPrinterDrivers(string pName, string pEnvironment, int level, IntPtr pDriverInfo, int cbBuf, out int pcbNeeded, out int pcReturned);
}
