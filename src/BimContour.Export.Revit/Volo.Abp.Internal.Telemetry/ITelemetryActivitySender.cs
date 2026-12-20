using System.Threading.Tasks;

namespace Volo.Abp.Internal.Telemetry;

internal interface ITelemetryActivitySender
{
	Task TrySendQueuedActivitiesAsync();
}
