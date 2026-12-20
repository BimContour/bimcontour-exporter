using System;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.Metrics;
using Microsoft.Extensions.Logging;

namespace Microsoft.Extensions.Hosting;

internal interface IHostApplicationBuilder
{
	IDictionary<object, object> Properties { get; }

	IConfigurationManager Configuration { get; }

	IHostEnvironment Environment { get; }

	ILoggingBuilder Logging { get; }

	IMetricsBuilder Metrics { get; }

	IServiceCollection Services { get; }

	void ConfigureContainer<TContainerBuilder>(IServiceProviderFactory<TContainerBuilder> factory, Action<TContainerBuilder>? configure = null) where TContainerBuilder : notnull;
}
