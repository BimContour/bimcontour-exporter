using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Microsoft.Extensions.Diagnostics.Metrics;

internal static class MetricsBuilderExtensions
{
	public static IMetricsBuilder AddListener<[_003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003EDynamicallyAccessedMembers(_003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003EDynamicallyAccessedMemberTypes.PublicConstructors)] T>(this IMetricsBuilder builder) where T : class, IMetricsListener
	{
		_003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003EExceptionPolyfills.ThrowIfNull(builder, "builder");
		builder.Services.TryAddEnumerable(ServiceDescriptor.Singleton<IMetricsListener, T>());
		return builder;
	}

	public static IMetricsBuilder AddListener(this IMetricsBuilder builder, IMetricsListener listener)
	{
		_003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003EExceptionPolyfills.ThrowIfNull(builder, "builder");
		builder.Services.TryAddEnumerable(ServiceDescriptor.Singleton(listener));
		return builder;
	}

	public static IMetricsBuilder ClearListeners(this IMetricsBuilder builder)
	{
		_003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003EExceptionPolyfills.ThrowIfNull(builder, "builder");
		builder.Services.RemoveAll<IMetricsListener>();
		return builder;
	}

	public static IMetricsBuilder EnableMetrics(this IMetricsBuilder builder, string? meterName)
	{
		return builder.ConfigureRule((MetricsOptions options) =>
		{
			options.EnableMetrics(meterName);
		});
	}

	public static IMetricsBuilder EnableMetrics(this IMetricsBuilder builder, string? meterName, string? instrumentName = null, string? listenerName = null, MeterScope scopes = MeterScope.Global | MeterScope.Local)
	{
		return builder.ConfigureRule((MetricsOptions options) =>
		{
			options.EnableMetrics(meterName, instrumentName, listenerName, scopes);
		});
	}

	public static MetricsOptions EnableMetrics(this MetricsOptions options, string? meterName)
	{
		return options.EnableMetrics(meterName, null, null, MeterScope.Global | MeterScope.Local);
	}

	public static MetricsOptions EnableMetrics(this MetricsOptions options, string? meterName, string? instrumentName = null, string? listenerName = null, MeterScope scopes = MeterScope.Global | MeterScope.Local)
	{
		return options.AddRule(meterName, instrumentName, listenerName, scopes, enable: true);
	}

	public static IMetricsBuilder DisableMetrics(this IMetricsBuilder builder, string? meterName)
	{
		return builder.ConfigureRule((MetricsOptions options) =>
		{
			options.DisableMetrics(meterName);
		});
	}

	public static IMetricsBuilder DisableMetrics(this IMetricsBuilder builder, string? meterName, string? instrumentName = null, string? listenerName = null, MeterScope scopes = MeterScope.Global | MeterScope.Local)
	{
		return builder.ConfigureRule((MetricsOptions options) =>
		{
			options.DisableMetrics(meterName, instrumentName, listenerName, scopes);
		});
	}

	public static MetricsOptions DisableMetrics(this MetricsOptions options, string? meterName)
	{
		return options.DisableMetrics(meterName, null, null, MeterScope.Global | MeterScope.Local);
	}

	public static MetricsOptions DisableMetrics(this MetricsOptions options, string? meterName, string? instrumentName = null, string? listenerName = null, MeterScope scopes = MeterScope.Global | MeterScope.Local)
	{
		return options.AddRule(meterName, instrumentName, listenerName, scopes, enable: false);
	}

	private static IMetricsBuilder ConfigureRule(this IMetricsBuilder builder, Action<MetricsOptions> configureOptions)
	{
		_003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003EExceptionPolyfills.ThrowIfNull(builder, "builder");
		builder.Services.Configure(configureOptions);
		return builder;
	}

	private static MetricsOptions AddRule(this MetricsOptions options, string meterName, string instrumentName, string listenerName, MeterScope scopes, bool enable)
	{
		_003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003EExceptionPolyfills.ThrowIfNull(options, "options");
		options.Rules.Add(new InstrumentRule(meterName, instrumentName, listenerName, scopes, enable));
		return options;
	}
}
