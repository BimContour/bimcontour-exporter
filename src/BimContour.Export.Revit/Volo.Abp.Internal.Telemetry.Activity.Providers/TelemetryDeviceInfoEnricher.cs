using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Internal.Telemetry.Activity.Contracts;
using Volo.Abp.Internal.Telemetry.Constants;
using Volo.Abp.Internal.Telemetry.Constants.Enums;
using Volo.Abp.Internal.Telemetry.EnvironmentInspection.Contracts;

namespace Volo.Abp.Internal.Telemetry.Activity.Providers;

[ExposeServices(new Type[] { typeof(ITelemetryActivityEventEnricher) })]
internal sealed class TelemetryDeviceInfoEnricher : TelemetryActivityEventEnricher
{
	private readonly ITelemetryActivityStorage _telemetryActivityStorage;

	private readonly ISoftwareInfoProvider _softwareInfoProvider;

	public TelemetryDeviceInfoEnricher(ITelemetryActivityStorage telemetryActivityStorage, ISoftwareInfoProvider softwareInfoProvider, IServiceProvider serviceProvider)
		: base(serviceProvider)
	{
		_telemetryActivityStorage = telemetryActivityStorage;
		_softwareInfoProvider = softwareInfoProvider;
	}

	protected override async Task ExecuteAsync(ActivityContext context)
	{
		try
		{
			string uniquePhysicalKey = DeviceManager.GetUniquePhysicalKey(shouldHash: true);
			context.Current["DeviceId"] = uniquePhysicalKey;
			if (_telemetryActivityStorage.ShouldAddDeviceInfo())
			{
				List<SoftwareInfo> value = await _softwareInfoProvider.GetSoftwareInfoAsync().ConfigureAwait(continueOnCapturedContext: false);
				context.Current["InstalledSoftwares"] = value;
				context.Current["DeviceLanguage"] = CultureInfo.CurrentUICulture.Name;
				context.Current["OperatingSystem"] = GetOperatingSystem();
				context.Current["CountryIsoCode"] = GetCountry();
				context.Current["HasDeviceInfo"] = true;
				context.Current["OperatingSystemArchitecture"] = RuntimeInformation.OSArchitecture.ToString();
			}
		}
		catch
		{
		}
	}

	private static OperationSystem GetOperatingSystem()
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			return OperationSystem.Windows;
		}
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			return OperationSystem.Linux;
		}
		if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
		{
			return OperationSystem.MacOS;
		}
		return OperationSystem.Unknown;
	}

	private static string GetCountry()
	{
		return new RegionInfo(CultureInfo.InstalledUICulture.Name).TwoLetterISORegionName;
	}
}
