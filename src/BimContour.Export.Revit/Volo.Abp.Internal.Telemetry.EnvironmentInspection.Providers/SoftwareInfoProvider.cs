using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Internal.Telemetry.EnvironmentInspection.Contracts;

namespace Volo.Abp.Internal.Telemetry.EnvironmentInspection.Providers;

internal class SoftwareInfoProvider : ISoftwareInfoProvider, ISingletonDependency
{
	private readonly IEnumerable<ISoftwareDetector> _softwareDetectors;

	public SoftwareInfoProvider(IEnumerable<ISoftwareDetector> softwareDetectors)
	{
		_softwareDetectors = softwareDetectors;
	}

	public async Task<List<SoftwareInfo>> GetSoftwareInfoAsync()
	{
		List<SoftwareInfo> result = new List<SoftwareInfo>();
		foreach (ISoftwareDetector softwareDetector in _softwareDetectors)
		{
			try
			{
				SoftwareInfo softwareInfo = await softwareDetector.DetectAsync().ConfigureAwait(continueOnCapturedContext: false);
				if (softwareInfo != null)
				{
					result.Add(softwareInfo);
				}
			}
			catch
			{
			}
		}
		return result;
	}
}
