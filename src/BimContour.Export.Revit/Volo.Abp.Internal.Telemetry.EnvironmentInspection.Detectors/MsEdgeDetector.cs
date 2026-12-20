using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Volo.Abp.Internal.Telemetry.Constants.Enums;
using Volo.Abp.Internal.Telemetry.EnvironmentInspection.Contracts;
using Volo.Abp.Internal.Telemetry.EnvironmentInspection.Core;

namespace Volo.Abp.Internal.Telemetry.EnvironmentInspection.Detectors;

internal sealed class MsEdgeDetector : SoftwareDetector
{
	public override string Name => "MsEdge";

	public override async Task<SoftwareInfo?> DetectAsync()
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Microsoft", "Edge", "Application", "msedge.exe");
			if (File.Exists(text))
			{
				return new SoftwareInfo(Name, GetFileVersion(text), null, SoftwareType.Browser);
			}
		}
		else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
		{
			string text2 = "/Applications/Microsoft Edge.app/Contents/MacOS/Microsoft Edge";
			if (File.Exists(text2))
			{
				string version = await ExecuteCommandAsync(text2, "--version").ConfigureAwait(continueOnCapturedContext: false);
				return new SoftwareInfo(Name, version, null, SoftwareType.Browser);
			}
		}
		else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			string text3 = "/usr/bin/microsoft-edge";
			if (File.Exists(text3))
			{
				string version2 = await ExecuteCommandAsync(text3, "--version").ConfigureAwait(continueOnCapturedContext: false);
				return new SoftwareInfo(Name, version2, null, SoftwareType.Browser);
			}
		}
		return null;
	}
}
