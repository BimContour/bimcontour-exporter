using System.Threading.Tasks;

namespace Volo.Abp.Internal.Telemetry.Activity.Contracts;

internal interface ITelemetryActivityEventEnricher
{
	int ExecutionOrder { get; }

	Task EnrichAsync(ActivityContext context);
}
