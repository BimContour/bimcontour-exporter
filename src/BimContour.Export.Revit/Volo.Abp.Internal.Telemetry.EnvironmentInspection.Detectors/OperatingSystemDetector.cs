using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Volo.Abp.Internal.Telemetry.Constants.Enums;
using Volo.Abp.Internal.Telemetry.EnvironmentInspection.Contracts;
using Volo.Abp.Internal.Telemetry.EnvironmentInspection.Core;

namespace Volo.Abp.Internal.Telemetry.EnvironmentInspection.Detectors;

internal sealed class OperatingSystemDetector : SoftwareDetector
{
	public override string Name
	{
		get
		{
			if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
			{
				if (!RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
				{
					return "Linux";
				}
				return "macOS";
			}
			return "Windows";
		}
	}

	public override async Task<SoftwareInfo?> DetectAsync()
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			return new SoftwareInfo(Name, Environment.OSVersion.Version.ToString(), null, SoftwareType.OperatingSystem);
		}
		if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
		{
			string version = await ExecuteCommandAsync("sw_vers", "-productVersion").ConfigureAwait(continueOnCapturedContext: false);
			return new SoftwareInfo(Name, version, GetMacUiTheme(), SoftwareType.OperatingSystem);
		}
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			string text = await ExecuteCommandAsync("lsb_release", "-ds").ConfigureAwait(continueOnCapturedContext: false);
			if (text == null)
			{
				text = await ExecuteCommandAsync("uname", "-r").ConfigureAwait(continueOnCapturedContext: false);
			}
			string text2 = text;
			string name = Name;
			string version2 = text2;
			return new SoftwareInfo(name, version2, await GetLinuxUiTheme().ConfigureAwait(continueOnCapturedContext: false), SoftwareType.OperatingSystem);
		}
		return null;
	}

	private async Task<string?> GetLinuxUiTheme()
	{
		string text = await ExecuteCommandAsync("gsettings", "get org.gnome.desktop.interface gtk-theme").ConfigureAwait(continueOnCapturedContext: false);
		if (!AbpStringExtensions.IsNullOrWhiteSpace(text) && text.ToLowerInvariant().Contains("dark"))
		{
			return "Dark";
		}
		return "Light";
	}

	private string? GetMacUiTheme()
	{
		try
		{
			using Process process = new Process();
			process.StartInfo = new ProcessStartInfo
			{
				FileName = "defaults",
				Arguments = "read -g AppleInterfaceStyle",
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false,
				CreateNoWindow = true
			};
			process.Start();
			string text = process.StandardOutput.ReadToEnd().Trim();
			process.WaitForExit();
			return (text == "Dark") ? "Dark" : "Light";
		}
		catch
		{
			return "Light";
		}
	}
}
