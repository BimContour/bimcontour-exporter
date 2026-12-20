using System.Threading.Tasks;

namespace Volo.Abp.Internal.Telemetry.Activity.Contracts;

internal interface ITelemetryActivityEventBuilder
{
	Task<ActivityEvent?> BuildAsync(ActivityContext context);
}
