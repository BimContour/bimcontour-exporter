using System;
using System.Diagnostics;
using System.IO;
using System.Management;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Volo.Abp.Internal.Telemetry.Constants;

internal static class DeviceManager
{
	public static string GetUniquePhysicalKey(bool shouldHash)
	{
		char c = '?';
		char c2 = '?';
		try
		{
			c = GetPlatformIdOrDefault();
			c2 = GetOsArchitectureOrDefault();
			string text;
			string text2;
			if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
			{
				text = GetUniqueKeyForWindows();
				text2 = "W";
			}
			else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
			{
				text = GetHarddiskSerialForLinux();
				text2 = "L";
			}
			else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
			{
				text = GetHarddiskSerialForOsX();
				text2 = "O";
			}
			else
			{
				text = GetNetworkAdapterSerial();
				text2 = "X";
			}
			if (shouldHash)
			{
				text = ConvertToMd5(text).ToUpperInvariant();
			}
			return text2 + c + c2 + "-" + text;
		}
		catch
		{
			return Guid.NewGuid().ToString();
		}
	}

	private static string GetNetworkAdapterSerial()
	{
		string result = string.Empty;
		NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
		foreach (NetworkInterface networkInterface in allNetworkInterfaces)
		{
			if (networkInterface.NetworkInterfaceType != NetworkInterfaceType.Loopback)
			{
				string text = networkInterface.GetPhysicalAddress().ToString();
				if (!string.IsNullOrEmpty(text))
				{
					result = text;
					break;
				}
			}
		}
		return result;
	}

	private static char GetPlatformIdOrDefault(char defaultValue = '*')
	{
		try
		{
			return ((int)Environment.OSVersion.Platform).ToString()[0];
		}
		catch
		{
			return defaultValue;
		}
	}

	private static string ConvertToMd5(string text)
	{
		using MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		return EncodeBase64(mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes(text)));
	}

	private static string EncodeBase64(byte[] ba)
	{
		StringBuilder stringBuilder = new StringBuilder(ba.Length * 2);
		foreach (byte b in ba)
		{
			stringBuilder.AppendFormat("{0:x2}", b);
		}
		return stringBuilder.ToString();
	}

	private static char GetOsArchitectureOrDefault(char defaultValue = '*')
	{
		try
		{
			return ((int)RuntimeInformation.OSArchitecture).ToString()[0];
		}
		catch
		{
			return defaultValue;
		}
	}

	private static string GetUniqueKeyForWindows()
	{
		try
		{
			return GetBaseBoardSerialNumberForWindows();
		}
		catch
		{
		}
		return GetWindowsMachineUniqueId();
	}

	private static string GetBaseBoardSerialNumberForWindows()
	{
		using ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT SerialNumber FROM Win32_BaseBoard");
		using ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
		if (managementObjectCollection.Count == 0)
		{
			throw new Exception("No unique computer ID found for this computer!");
		}
		ManagementObjectCollection.ManagementObjectEnumerator enumerator = managementObjectCollection.GetEnumerator();
		enumerator.MoveNext();
		return enumerator.Current.GetPropertyValue("SerialNumber").ToString();
	}

	private static string GetWindowsMachineUniqueId()
	{
		return RunCommandAndGetOutput("powershell (Get-CimInstance -Class Win32_ComputerSystemProduct).UUID");
	}

	private static string GetHarddiskSerialForLinux()
	{
		return RunCommandAndGetOutput("udevadm info --query=all --name=/dev/sda | grep ID_SERIAL_SHORT | tr -d \"ID_SERIAL_SHORT=:\"");
	}

	private static string GetHarddiskSerialForOsX()
	{
		return RunCommandAndGetOutput(Regex.Replace("ioreg -rd1 -c IOPlatformExpertDevice | awk '/IOPlatformUUID/ { split($0, line, \"\\\"\"); printf(\"%s\\n\", line[4]); }'", "(\\\\*)\"", "$1$1\\\""));
	}

	private static string RunCommandAndGetOutput(string command)
	{
		string text = "";
		using (Process process = new Process())
		{
			process.StartInfo = new ProcessStartInfo(GetFileName())
			{
				Arguments = GetArguments(command),
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true
			};
			process.Start();
			process?.WaitForExit();
			using StreamReader streamReader = process.StandardOutput;
			using StreamReader streamReader2 = process.StandardError;
			text = streamReader.ReadToEnd();
			text += streamReader2.ReadToEnd();
		}
		return text.Trim();
	}

	private static string GetFileName()
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX) || RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			string[] array = new string[4] { "/bin/bash", "/usr/bin/bash", "/bin/sh", "/usr/bin/sh" };
			foreach (string text in array)
			{
				try
				{
					if (File.Exists(text))
					{
						return text;
					}
				}
				catch
				{
				}
			}
			return "/bin/bash";
		}
		return "cmd.exe";
	}

	private static string GetArguments(string command)
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX) || RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			return "-c \"" + command + "\"";
		}
		return "/C \"" + command + "\"";
	}
}
