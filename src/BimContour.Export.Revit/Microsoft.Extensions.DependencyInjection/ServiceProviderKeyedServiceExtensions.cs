using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Extensions.DependencyInjection;

internal static class ServiceProviderKeyedServiceExtensions
{
	public static T? GetKeyedService<T>(this IServiceProvider provider, object? serviceKey)
	{
		_003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003EExceptionPolyfills.ThrowIfNull(provider, "provider");
		if (provider is IKeyedServiceProvider keyedServiceProvider)
		{
			return (T)keyedServiceProvider.GetKeyedService(typeof(T), serviceKey);
		}
		throw new InvalidOperationException(_003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003ESR.KeyedServicesNotSupported);
	}

	public static object? GetKeyedService(this IServiceProvider provider, Type serviceType, object? serviceKey)
	{
		_003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003EExceptionPolyfills.ThrowIfNull(provider, "provider");
		_003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003EExceptionPolyfills.ThrowIfNull(serviceType, "serviceType");
		if (provider is IKeyedServiceProvider keyedServiceProvider)
		{
			return keyedServiceProvider.GetKeyedService(serviceType, serviceKey);
		}
		throw new InvalidOperationException(_003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003ESR.KeyedServicesNotSupported);
	}

	public static object GetRequiredKeyedService(this IServiceProvider provider, Type serviceType, object? serviceKey)
	{
		_003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003EExceptionPolyfills.ThrowIfNull(provider, "provider");
		_003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003EExceptionPolyfills.ThrowIfNull(serviceType, "serviceType");
		if (provider is IKeyedServiceProvider keyedServiceProvider)
		{
			return keyedServiceProvider.GetRequiredKeyedService(serviceType, serviceKey);
		}
		throw new InvalidOperationException(_003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003ESR.KeyedServicesNotSupported);
	}

	public static T GetRequiredKeyedService<T>(this IServiceProvider provider, object? serviceKey) where T : notnull
	{
		_003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003EExceptionPolyfills.ThrowIfNull(provider, "provider");
		return (T)provider.GetRequiredKeyedService(typeof(T), serviceKey);
	}

	public static IEnumerable<T> GetKeyedServices<T>(this IServiceProvider provider, object? serviceKey)
	{
		_003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003EExceptionPolyfills.ThrowIfNull(provider, "provider");
		return provider.GetRequiredKeyedService<IEnumerable<T>>(serviceKey);
	}

	[_003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003ERequiresDynamicCode("The native code for an IEnumerable<serviceType> might not be available at runtime.")]
	public static IEnumerable<object?> GetKeyedServices(this IServiceProvider provider, Type serviceType, object? serviceKey)
	{
		_003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003EExceptionPolyfills.ThrowIfNull(provider, "provider");
		_003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003EExceptionPolyfills.ThrowIfNull(serviceType, "serviceType");
		Type serviceType2 = typeof(IEnumerable<>).MakeGenericType(serviceType);
		return (IEnumerable<object>)provider.GetRequiredKeyedService(serviceType2, serviceKey);
	}
}
