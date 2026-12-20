using System;
using System.Runtime.CompilerServices;

namespace Volo.Abp.Internal.Telemetry.Activity.Storage;

internal static class TelemetryPeriod
{
	private const string TestModeEnvironmentVariable = "ABP_TELEMETRY_TEST_MODE";

	[CompilerGenerated]
	private static int MaxActivityRetryCount__BackingField;

	[CompilerGenerated]
	private static TimeSpan MaxFailedActivityAge__BackingField;

	public static TimeSpan ActivitySendPeriod { get; }

	public static TimeSpan InformationSendPeriod { get; }

	public static int MaxActivityRetryCount
	{
		[CompilerGenerated]
		get
		{
			return MaxActivityRetryCount__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MaxActivityRetryCount__BackingField = value;
		}
	}

	public static TimeSpan MaxFailedActivityAge
	{
		[CompilerGenerated]
		get
		{
			return MaxFailedActivityAge__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MaxFailedActivityAge__BackingField = value;
		}
	}

	static TelemetryPeriod()
	{
		MaxActivityRetryCount__BackingField = 3;
		MaxFailedActivityAge__BackingField = TimeSpan.FromDays(30.0);
		bool flag = IsTestModeEnabled();
		InformationSendPeriod = (flag ? TimeSpan.FromSeconds(15.0) : TimeSpan.FromDays(2.0));
		ActivitySendPeriod = (flag ? TimeSpan.FromSeconds(5.0) : TimeSpan.FromDays(1.0));
	}

	private static bool IsTestModeEnabled()
	{
		bool result;
		return bool.TryParse(Environment.GetEnvironmentVariable("ABP_TELEMETRY_TEST_MODE", EnvironmentVariableTarget.User), out result) & result;
	}
}
