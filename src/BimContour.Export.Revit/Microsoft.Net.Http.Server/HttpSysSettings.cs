using System;
using System.Globalization;
using System.IO;
using System.Security;
using Microsoft.Win32;

namespace Microsoft.Net.Http.Server;

internal static class HttpSysSettings
{
	private const string HttpSysParametersKey = "System\\CurrentControlSet\\Services\\HTTP\\Parameters";

	private const bool EnableNonUtf8Default = true;

	private const bool FavorUtf8Default = true;

	private const string EnableNonUtf8Name = "EnableNonUtf8";

	private const string FavorUtf8Name = "FavorUtf8";

	private static volatile bool enableNonUtf8;

	private static volatile bool favorUtf8;

	internal static bool EnableNonUtf8 => enableNonUtf8;

	internal static bool FavorUtf8 => favorUtf8;

	static HttpSysSettings()
	{
		enableNonUtf8 = true;
		favorUtf8 = true;
		ReadHttpSysRegistrySettings();
	}

	private static void ReadHttpSysRegistrySettings()
	{
		try
		{
			RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("System\\CurrentControlSet\\Services\\HTTP\\Parameters");
			if (registryKey == null)
			{
				LogWarning("ReadHttpSysRegistrySettings", "The Http.Sys registry key is null.", "System\\CurrentControlSet\\Services\\HTTP\\Parameters");
				return;
			}
			using (registryKey)
			{
				enableNonUtf8 = ReadRegistryValue(registryKey, "EnableNonUtf8", defaultValue: true);
				favorUtf8 = ReadRegistryValue(registryKey, "FavorUtf8", defaultValue: true);
			}
		}
		catch (SecurityException e)
		{
			LogRegistryException("ReadHttpSysRegistrySettings", e);
		}
		catch (ObjectDisposedException e2)
		{
			LogRegistryException("ReadHttpSysRegistrySettings", e2);
		}
	}

	private static bool ReadRegistryValue(RegistryKey key, string valueName, bool defaultValue)
	{
		try
		{
			if (key.GetValue(valueName) != null && key.GetValueKind(valueName) == RegistryValueKind.DWord)
			{
				return Convert.ToBoolean(key.GetValue(valueName), CultureInfo.InvariantCulture);
			}
		}
		catch (UnauthorizedAccessException e)
		{
			LogRegistryException("ReadRegistryValue", e);
		}
		catch (IOException e2)
		{
			LogRegistryException("ReadRegistryValue", e2);
		}
		catch (SecurityException e3)
		{
			LogRegistryException("ReadRegistryValue", e3);
		}
		catch (ObjectDisposedException e4)
		{
			LogRegistryException("ReadRegistryValue", e4);
		}
		return defaultValue;
	}

	private static void LogRegistryException(string methodName, Exception e)
	{
		LogWarning(methodName, "Unable to access the Http.Sys registry value.", "System\\CurrentControlSet\\Services\\HTTP\\Parameters", e);
	}

	private static void LogWarning(string methodName, string message, params object[] args)
	{
	}
}
