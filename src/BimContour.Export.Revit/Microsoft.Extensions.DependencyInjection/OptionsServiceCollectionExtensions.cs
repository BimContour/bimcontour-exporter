using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Microsoft.Extensions.DependencyInjection;

internal static class OptionsServiceCollectionExtensions
{
	public static IServiceCollection AddOptions(this IServiceCollection services)
	{
		_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EExceptionPolyfills.ThrowIfNull(services, "services");
		services.TryAdd(ServiceDescriptor.Singleton(typeof(IOptions<>), typeof(UnnamedOptionsManager<>)));
		services.TryAdd(ServiceDescriptor.Scoped(typeof(IOptionsSnapshot<>), typeof(OptionsManager<>)));
		services.TryAdd(ServiceDescriptor.Singleton(typeof(IOptionsMonitor<>), typeof(OptionsMonitor<>)));
		services.TryAdd(ServiceDescriptor.Transient(typeof(IOptionsFactory<>), typeof(OptionsFactory<>)));
		services.TryAdd(ServiceDescriptor.Singleton(typeof(IOptionsMonitorCache<>), typeof(OptionsCache<>)));
		return services;
	}

	public static OptionsBuilder<TOptions> AddOptionsWithValidateOnStart<[_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMembers(_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] TOptions>(this IServiceCollection services, string? name = null) where TOptions : class
	{
		return new OptionsBuilder<TOptions>(services, name ?? Microsoft.Extensions.Options.Options.DefaultName).ValidateOnStart();
	}

	public static OptionsBuilder<TOptions> AddOptionsWithValidateOnStart<[_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMembers(_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] TOptions, [_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMembers(_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMemberTypes.PublicConstructors)] TValidateOptions>(this IServiceCollection services, string? name = null) where TOptions : class where TValidateOptions : class, IValidateOptions<TOptions>
	{
		services.AddOptions().TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<TOptions>, TValidateOptions>());
		return new OptionsBuilder<TOptions>(services, name ?? Microsoft.Extensions.Options.Options.DefaultName).ValidateOnStart();
	}

	public static IServiceCollection Configure<TOptions>(this IServiceCollection services, Action<TOptions> configureOptions) where TOptions : class
	{
		return services.Configure(Microsoft.Extensions.Options.Options.DefaultName, configureOptions);
	}

	public static IServiceCollection Configure<TOptions>(this IServiceCollection services, string? name, Action<TOptions> configureOptions) where TOptions : class
	{
		_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EExceptionPolyfills.ThrowIfNull(services, "services");
		_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EExceptionPolyfills.ThrowIfNull(configureOptions, "configureOptions");
		services.AddOptions();
		services.AddSingleton((IConfigureOptions<TOptions>)new ConfigureNamedOptions<TOptions>(name, configureOptions));
		return services;
	}

	public static IServiceCollection ConfigureAll<TOptions>(this IServiceCollection services, Action<TOptions> configureOptions) where TOptions : class
	{
		return services.Configure(null, configureOptions);
	}

	public static IServiceCollection PostConfigure<TOptions>(this IServiceCollection services, Action<TOptions> configureOptions) where TOptions : class
	{
		return services.PostConfigure(Microsoft.Extensions.Options.Options.DefaultName, configureOptions);
	}

	public static IServiceCollection PostConfigure<TOptions>(this IServiceCollection services, string? name, Action<TOptions> configureOptions) where TOptions : class
	{
		_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EExceptionPolyfills.ThrowIfNull(services, "services");
		_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EExceptionPolyfills.ThrowIfNull(configureOptions, "configureOptions");
		services.AddOptions();
		services.AddSingleton((IPostConfigureOptions<TOptions>)new PostConfigureOptions<TOptions>(name, configureOptions));
		return services;
	}

	public static IServiceCollection PostConfigureAll<TOptions>(this IServiceCollection services, Action<TOptions> configureOptions) where TOptions : class
	{
		return services.PostConfigure(null, configureOptions);
	}

	public static IServiceCollection ConfigureOptions<[_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMembers(_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMemberTypes.PublicConstructors)] TConfigureOptions>(this IServiceCollection services) where TConfigureOptions : class
	{
		return services.ConfigureOptions(typeof(TConfigureOptions));
	}

	private static IEnumerable<Type> FindConfigurationServices(Type type)
	{
		Type[] array = GetInterfacesOnType(type);
		foreach (Type type2 in array)
		{
			if (type2.IsGenericType)
			{
				Type genericTypeDefinition = type2.GetGenericTypeDefinition();
				if (genericTypeDefinition == typeof(IConfigureOptions<>) || genericTypeDefinition == typeof(IPostConfigureOptions<>) || genericTypeDefinition == typeof(IValidateOptions<>))
				{
					yield return type2;
				}
			}
		}
		[_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EUnconditionalSuppressMessage("ReflectionAnalysis", "IL2070:UnrecognizedReflectionPattern", Justification = "This method only looks for interfaces referenced in its code. The trimmer will keep the interface and thus all of its implementations in that case. The call to GetInterfaces may return less results in trimmed apps, but it will include the interfaces this method looks for if they should be there.")]
		static Type[] GetInterfacesOnType(Type t)
		{
			return t.GetInterfaces();
		}
	}

	private static void ThrowNoConfigServices(Type type)
	{
		throw new InvalidOperationException((type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Action<>)) ? _003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003ESR.Error_NoConfigurationServicesAndAction : _003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003ESR.Error_NoConfigurationServices);
	}

	public static IServiceCollection ConfigureOptions(this IServiceCollection services, [_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMembers(_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EDynamicallyAccessedMemberTypes.PublicConstructors)] Type configureType)
	{
		services.AddOptions();
		bool flag = false;
		foreach (Type item in FindConfigurationServices(configureType))
		{
			services.AddTransient(item, configureType);
			flag = true;
		}
		if (!flag)
		{
			ThrowNoConfigServices(configureType);
		}
		return services;
	}

	public static IServiceCollection ConfigureOptions(this IServiceCollection services, object configureInstance)
	{
		services.AddOptions();
		Type type = configureInstance.GetType();
		bool flag = false;
		foreach (Type item in FindConfigurationServices(type))
		{
			services.AddSingleton(item, configureInstance);
			flag = true;
		}
		if (!flag)
		{
			ThrowNoConfigServices(type);
		}
		return services;
	}

	public static OptionsBuilder<TOptions> AddOptions<TOptions>(this IServiceCollection services) where TOptions : class
	{
		return services.AddOptions<TOptions>(Microsoft.Extensions.Options.Options.DefaultName);
	}

	public static OptionsBuilder<TOptions> AddOptions<TOptions>(this IServiceCollection services, string? name) where TOptions : class
	{
		_003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EExceptionPolyfills.ThrowIfNull(services, "services");
		services.AddOptions();
		return new OptionsBuilder<TOptions>(services, name);
	}
}
