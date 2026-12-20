using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;

namespace CommunityToolkit.Mvvm.DependencyInjection;

internal sealed class Ioc : IServiceProvider
{
	private volatile IServiceProvider? serviceProvider;

	public static Ioc Default { get; } = new Ioc();

	public object? GetService(Type serviceType)
	{
		System.ExceptionPolyfills.ThrowIfNull(serviceType, "serviceType");
		IServiceProvider? serviceProvider = this.serviceProvider;
		if (serviceProvider == null)
		{
			ThrowInvalidOperationExceptionForMissingInitialization();
		}
		return serviceProvider.GetService(serviceType);
	}

	public T? GetService<T>() where T : class
	{
		IServiceProvider? serviceProvider = this.serviceProvider;
		if (serviceProvider == null)
		{
			ThrowInvalidOperationExceptionForMissingInitialization();
		}
		return (T)serviceProvider.GetService(typeof(T));
	}

	public T GetRequiredService<T>() where T : class
	{
		IServiceProvider? serviceProvider = this.serviceProvider;
		if (serviceProvider == null)
		{
			ThrowInvalidOperationExceptionForMissingInitialization();
		}
		T val = (T)serviceProvider.GetService(typeof(T));
		if (val == null)
		{
			ThrowInvalidOperationExceptionForUnregisteredType();
		}
		return val;
	}

	public void ConfigureServices(IServiceProvider serviceProvider)
	{
		System.ExceptionPolyfills.ThrowIfNull(serviceProvider, "serviceProvider");
		if (Interlocked.CompareExchange(ref this.serviceProvider, serviceProvider, null) != null)
		{
			ThrowInvalidOperationExceptionForRepeatedConfiguration();
		}
	}

	[_003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003EDoesNotReturn]
	private static void ThrowInvalidOperationExceptionForMissingInitialization()
	{
		throw new InvalidOperationException("The service provider has not been configured yet.");
	}

	[_003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003EDoesNotReturn]
	private static void ThrowInvalidOperationExceptionForUnregisteredType()
	{
		throw new InvalidOperationException("The requested service type was not registered.");
	}

	[_003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003EDoesNotReturn]
	private static void ThrowInvalidOperationExceptionForRepeatedConfiguration()
	{
		throw new InvalidOperationException("The default service provider has already been configured.");
	}
}
