using System;
using System.Threading.Tasks;
using Volo.Abp.Internal.Telemetry.Constants.Enums;
using Volo.Abp.Internal.Telemetry.EnvironmentInspection.Contracts;
using Volo.Abp.Internal.Telemetry.EnvironmentInspection.Core;

namespace Volo.Abp.Internal.Telemetry.EnvironmentInspection.Detectors;

internal class NodeJsDetector : SoftwareDetector
{
	public override string Name => "Node.js";

	public override async Task<SoftwareInfo?> DetectAsync()
	{
		try
		{
			string text = await ExecuteCommandAsync("node", "-v").ConfigureAwait(continueOnCapturedContext: false);
			if (AbpStringExtensions.IsNullOrWhiteSpace(text))
			{
				return null;
			}
			string version = text.Trim().TrimStart('v');
			return new SoftwareInfo(Name, version, null, SoftwareType.Others);
		}
		catch
		{
			return null;
		}
	}
}
