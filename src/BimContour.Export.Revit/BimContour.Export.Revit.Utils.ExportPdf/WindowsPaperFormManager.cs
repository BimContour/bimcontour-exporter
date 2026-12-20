using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using NLog;

namespace BimContour.Export.Revit.Utils.ExportPdf;

internal static class WindowsPaperFormManager
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct PrinterDefaults
	{
		public string pDatatype;

		public IntPtr pDevMode;

		public int DesiredAccess;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct FormInfo1
	{
		public int Flags;

		public string pName;

		public SizeL Size;

		public RectL ImageableArea;
	}

	private struct FormInfo1Native
	{
		public int Flags;

		public IntPtr pName;

		public SizeL Size;

		public RectL ImageableArea;
	}

	private struct SizeL
	{
		public int cx;

		public int cy;
	}

	private struct RectL
	{
		public int left;

		public int top;

		public int right;

		public int bottom;
	}

	private enum SendMessageTimeoutFlags
	{
		SmtoNormal
	}

	private static readonly ILogger Logger = LogManager.LogFactory.GetCurrentClassLogger();

	private const int FormUserDefined = 0;

	private const int ServerAccessAdminister = 1;

	private const int WmSettingChange = 26;

	private const int HwndBroadcast = 65535;

	public static bool TryAddCustomPaperSize(string printerName, string formName, double widthMm, double heightMm, out string errorMessage)
	{
		errorMessage = null;
		bool gpdPatched = false;
		if (!MicrosoftPrintToPdfCustomSizeEnabler.TryEnsureCustomSizeSupport(printerName, out var errorMessage2, out gpdPatched))
		{
			errorMessage = errorMessage2;
			return false;
		}
		if (gpdPatched && !PrintSpoolerService.TryRestart(out var errorMessage3))
		{
			Logger.Warn("[PDF_PRINT] GPD пропатчен, но не удалось перезапустить Spooler: {0}", errorMessage3);
		}
		if (TryFormExists(formName))
		{
			Logger.Debug("[PDF_PRINT] Формат «{0}» уже есть в базе форм Windows.", formName);
			return true;
		}
		if (!TryAddFormToPrintServer(formName, widthMm, heightMm, out errorMessage))
		{
			return false;
		}
		NotifySettingsChanged();
		Logger.Info("[PDF_PRINT] Создан формат «{0}» ({1:0.#} x {2:0.#} мм).", formName, widthMm, heightMm);
		return true;
	}

	private static bool TryAddFormToPrintServer(string formName, double widthMm, double heightMm, out string errorMessage)
	{
		errorMessage = null;
		int num = ToThousandthsOfMillimeter(widthMm);
		int num2 = ToThousandthsOfMillimeter(heightMm);
		FormInfo1 pForm = new FormInfo1
		{
			Flags = 0,
			pName = formName,
			Size = new SizeL
			{
				cx = num,
				cy = num2
			},
			ImageableArea = new RectL
			{
				left = 0,
				top = 0,
				right = num,
				bottom = num2
			}
		};
		PrinterDefaults pDefault = new PrinterDefaults
		{
			pDatatype = null,
			pDevMode = IntPtr.Zero,
			DesiredAccess = 1
		};
		if (!OpenPrinter(null, out var phPrinter, ref pDefault))
		{
			errorMessage = BuildWin32Error("Не удалось открыть локальный сервер печати");
			return false;
		}
		try
		{
			DeleteForm(phPrinter, formName);
			if (!AddForm(phPrinter, 1, ref pForm))
			{
				errorMessage = BuildWin32Error("Не удалось добавить формат «" + formName + "» на сервер печати");
				return false;
			}
		}
		finally
		{
			ClosePrinter(phPrinter);
		}
		return true;
	}

	private static bool TryFormExists(string formName)
	{
		PrinterDefaults pDefault = new PrinterDefaults
		{
			pDatatype = null,
			pDevMode = IntPtr.Zero,
			DesiredAccess = 1
		};
		if (!OpenPrinter(null, out var phPrinter, ref pDefault))
		{
			Logger.Debug("[PDF_PRINT] TryFormExists: OpenPrinter failed, win32={0}", Marshal.GetLastWin32Error());
			return false;
		}
		try
		{
			EnumForms(phPrinter, 1, IntPtr.Zero, 0, out var pcbNeeded, out var pcReturned);
			int lastWin32Error = Marshal.GetLastWin32Error();
			if (pcbNeeded <= 0)
			{
				Logger.Debug("[PDF_PRINT] TryFormExists: probe needed={0}, win32={1}", pcbNeeded, lastWin32Error);
				return false;
			}
			IntPtr intPtr = Marshal.AllocHGlobal(pcbNeeded);
			try
			{
				if (!EnumForms(phPrinter, 1, intPtr, pcbNeeded, out pcReturned, out var pcReturned2))
				{
					Logger.Debug("[PDF_PRINT] TryFormExists: EnumForms failed, win32={0}", Marshal.GetLastWin32Error());
					return false;
				}
				int offset = Marshal.SizeOf<FormInfo1Native>();
				IntPtr intPtr2 = intPtr;
				for (int i = 0; i < pcReturned2; i++)
				{
					if (string.Equals(Marshal.PtrToStringUni(Marshal.PtrToStructure<FormInfo1Native>(intPtr2).pName), formName, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
					intPtr2 = IntPtr.Add(intPtr2, offset);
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
		return false;
	}

	private static void NotifySettingsChanged()
	{
		SendMessageTimeout(new IntPtr(65535), 26, IntPtr.Zero, IntPtr.Zero, SendMessageTimeoutFlags.SmtoNormal, 1000u, out var _);
	}

	private static int ToThousandthsOfMillimeter(double mm)
	{
		return (int)Math.Round(mm * 1000.0, MidpointRounding.AwayFromZero);
	}

	private static string BuildWin32Error(string prefix)
	{
		int lastWin32Error = Marshal.GetLastWin32Error();
		if (lastWin32Error == 0)
		{
			return prefix;
		}
		return $"{prefix}. Win32 error {lastWin32Error}: {new Win32Exception(lastWin32Error).Message}";
	}

	[DllImport("winspool.drv", CharSet = CharSet.Unicode, EntryPoint = "OpenPrinterW", SetLastError = true)]
	private static extern bool OpenPrinter(string pPrinterName, out IntPtr phPrinter, ref PrinterDefaults pDefault);

	[DllImport("winspool.drv", SetLastError = true)]
	private static extern bool ClosePrinter(IntPtr hPrinter);

	[DllImport("winspool.drv", CharSet = CharSet.Unicode, EntryPoint = "AddFormW", SetLastError = true)]
	private static extern bool AddForm(IntPtr hPrinter, int level, ref FormInfo1 pForm);

	[DllImport("winspool.drv", CharSet = CharSet.Unicode, EntryPoint = "DeleteFormW", SetLastError = true)]
	private static extern bool DeleteForm(IntPtr hPrinter, string pFormName);

	[DllImport("winspool.drv", CharSet = CharSet.Unicode, EntryPoint = "EnumFormsW", SetLastError = true)]
	private static extern bool EnumForms(IntPtr hPrinter, int level, IntPtr pForm, int cbBuf, out int pcbNeeded, out int pcReturned);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern IntPtr SendMessageTimeout(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam, SendMessageTimeoutFlags fuFlags, uint uTimeout, out IntPtr lpdwResult);
}
