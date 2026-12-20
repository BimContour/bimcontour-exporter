using Microsoft.Extensions.DependencyInjection;

namespace Microsoft.Extensions.Diagnostics.Metrics;

internal interface IMetricsBuilder
{
	IServiceCollection Services { get; }
}
