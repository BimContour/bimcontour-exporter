using System;

namespace Volo.Abp.Internal.Telemetry.Activity.Storage;

internal class FailedActivityInfo
{
	public DateTimeOffset FirstFailTime { get; set; }

	public DateTimeOffset LastFailTime { get; set; }

	public int RetryCount { get; set; }

	public bool IsExpired()
	{
		DateTimeOffset utcNow = DateTimeOffset.UtcNow;
		if (RetryCount < TelemetryPeriod.MaxActivityRetryCount)
		{
			return utcNow - FirstFailTime > TelemetryPeriod.MaxFailedActivityAge;
		}
		return true;
	}
}
