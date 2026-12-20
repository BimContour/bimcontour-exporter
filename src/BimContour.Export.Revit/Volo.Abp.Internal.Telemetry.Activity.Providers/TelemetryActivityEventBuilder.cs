using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.DynamicProxy;
using Volo.Abp.Internal.Telemetry.Activity.Contracts;

namespace Volo.Abp.Internal.Telemetry.Activity.Providers;

internal class TelemetryActivityEventBuilder : ITelemetryActivityEventBuilder, ITransientDependency
{
	private readonly List<ITelemetryActivityEventEnricher> _activityEnrichers;

	public TelemetryActivityEventBuilder(IEnumerable<ITelemetryActivityEventEnricher> activityDataEnrichers)
	{
		_activityEnrichers = (from x in activityDataEnrichers.Where(FilterEnricher)
			orderby x.ExecutionOrder descending
			select x).ToList();
	}

	public virtual async Task<ActivityEvent?> BuildAsync(ActivityContext context)
	{
		foreach (ITelemetryActivityEventEnricher activityEnricher in _activityEnrichers)
		{
			try
			{
				await activityEnricher.EnrichAsync(context).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
			}
			if (context.IsTerminated)
			{
				return null;
			}
		}
		return context.Current;
	}

	private static bool FilterEnricher(ITelemetryActivityEventEnricher enricher)
	{
		if (ProxyHelper.GetUnProxiedType(enricher).Assembly.FullName.StartsWith("Volo."))
		{
			return !(enricher is IHasParentTelemetryActivityEventEnricher<TelemetryActivityEventEnricher>);
		}
		return false;
	}
}
