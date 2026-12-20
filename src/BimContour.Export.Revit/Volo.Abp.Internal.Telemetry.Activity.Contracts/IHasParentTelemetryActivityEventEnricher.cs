using Volo.Abp.Internal.Telemetry.Activity.Providers;

namespace Volo.Abp.Internal.Telemetry.Activity.Contracts;

internal interface IHasParentTelemetryActivityEventEnricher<out TParent> where TParent : TelemetryActivityEventEnricher
{
}
