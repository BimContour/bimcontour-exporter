using System.Collections.Generic;

namespace Microsoft.Extensions.Diagnostics.Metrics;

internal class MetricsOptions
{
	public IList<InstrumentRule> Rules { get; } = new List<InstrumentRule>();
}
